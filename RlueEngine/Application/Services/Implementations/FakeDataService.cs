using RuleBuilderInfra.Application.PresentationModels;
using RuleBuilderInfra.Application.PresentationModels.BuisinessEngineModels;
using RuleBuilderInfra.Application.Services.Contracts;
using RuleBuilderInfra.Domain.Entities;
using RuleBuilderInfra.Persistence;
using RuleBuilderInfra.Persistence.Repositories.Contracts;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace RuleBuilderInfra.Application.Services.Implementations
{
    public class FakeDataService : BaseService, IFakeDataService
    {
        private readonly IFakeDataRepository _fakeDataRepository;
        private readonly IConditionService _conditionService;
        private readonly IConditionRepository _conditionRepository;
        private readonly IRuleEntityRepository _ruleEntityRepository;
        private readonly IRuleManagerService _ruleManagerService;
        private readonly ICallingBusinessServiceMediator<MainDatabase> _callingBusinessServiceMediator;
        private readonly IServiceProvider _serviceProvider;
        public FakeDataService(IRuleEngineUnitOfWork unitOfWork,
                                IServiceProvider serviceProvider,
                                IFakeDataRepository fakeDataRepository,
                                IRuleEntityRepository ruleEntityRepository,
                                IConditionRepository conditionRepository,
                                IConditionService conditionService,
                                ICallingBusinessServiceMediator<MainDatabase> callingBusinessServiceMediator,
                                IRuleManagerService ruleManagerService) : base(unitOfWork)
        {
            this._fakeDataRepository = fakeDataRepository;
            this._ruleEntityRepository = ruleEntityRepository;
            this._conditionRepository = conditionRepository;
            this._conditionService = conditionService;
            _callingBusinessServiceMediator = callingBusinessServiceMediator;
            _ruleManagerService = ruleManagerService;
            this._serviceProvider = serviceProvider;
        }

        public async Task<List<FakeDataEntity>> GetDistencteMovieAsync()
        {
            return await _fakeDataRepository.GetDistinctByMovies();
        }

        public async Task<List<FakeDataEntity>> GetDistencteProvincesAsync()
        {

            return await _fakeDataRepository.GetDistinctByProvinces();
        }

        public async Task<List<FakeDataEntity>> GetDistributerByMovieOrProvinceAsync(string province, string movie)
        {
            try
            {
                return await _fakeDataRepository.GetDistributerByMovieOrProvinceAsync(province, movie);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public async Task<TaxCalculatorForFakeModelResponse> CallTaxServices(FakeDataModelSample sampleData, int EarnedAmount, CancellationToken cancellationToken)
        {
            try
            {
                var generatedQuery = await this._conditionService.GetOrderedExpression(CommonUtility.GeneratingQuery(sampleData.RuleEntity), cancellationToken);
                var ruleEntity = await _ruleEntityRepository.GetRuleEntityByQueryExpression("RuleBuilderInfra.Domain.Entities.FakeDataEntity", "RuleBuilderInfra.Domain", generatedQuery);
                if (ruleEntity == null)
                    throw new Exception("Not found any rule for this data");

                var clientParams = new TaxCalculatorClient { EarnedAmount = sampleData.EarnedAmount };
                var result = _callingBusinessServiceMediator.InvokeAsync(ruleEntity.Id, this._serviceProvider, cancellationToken, clientParams).Result as TaxCalculatorForFakeModelResponse;
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            throw new NotImplementedException();
        }


        private List<ConditionRuleEntity> ConvertObjectToConditionRuleEntity(FakeRule fakeRule)
        {
            var result = new List<ConditionRuleEntity>();
            var properties = fakeRule.GetType().GetProperties();
            var totalRecords = properties.Length - 1;
            int currentIndex = 0;
            var conditionEntity = _conditionRepository.GetConditionsByCodes("AND").Result.FirstOrDefault();

            ConditionRuleEntity element = null;

            foreach (var item in properties)
            {
                element = new ConditionRuleEntity();
                element.ConditionEntity = conditionEntity;
                var PropertyName = item.Name;
                var PropertyValue = item.GetValue(fakeRule).ToString();
                var OperatorCode = "Eq";

                element.Id = currentIndex;
                element.ParentId = result.Count == 0 ? null : result.FirstOrDefault().Id;
                element.Parent = result.Count == 0 ? null : result.FirstOrDefault();
                element.PropertyName = PropertyName;
                element.OperatorTypeCode = OperatorCode;
                element.Value = PropertyValue;
                result.Add(element);
                currentIndex++;
            }
            return result;
        }





    }
}
