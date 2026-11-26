using RuleBuilderInfra.Application.PresentationModels;
using RuleBuilderInfra.Application.Services.Contracts;
using RuleBuilderInfra.Domain.Entities;
using RuleBuilderInfra.Persistence;
using RuleBuilderInfra.Persistence.Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Application.Services.Implementations
{
    public class ConditionService : BaseService, IConditionService
    {

        private readonly IConditionRepository _conditionRepository;
        private readonly IOperatorTypesRepository _operatorTypesRepository;
        private readonly IRuleEntityRepository _ruleEntityRepository;

        public ConditionService(IRuleEngineUnitOfWork unitOfWork,
                                IConditionRepository conditionRepository,
                                IRuleEntityRepository ruleEntityRepository,
                                IOperatorTypesRepository operatorTypesRepository) : base(unitOfWork)
        {
            this._conditionRepository = conditionRepository;
            this._operatorTypesRepository = operatorTypesRepository;
            this._ruleEntityRepository = ruleEntityRepository;
        }

        public Task<List<ConditionEntity>> GetCondifitionEntityByCodeAsync()
        {
            return _conditionRepository.GetAllConditions();
        }

        public async Task<List<ConditionEntity>> GetConditionEntitiesAsync()
        {
            var conditionEntities = await _conditionRepository.GetAllConditions();
            return conditionEntities;
        }

        public async Task UpdateCondition(RuleEntity dbEntity, RuleEntity newEntity, CancellationToken cancellationToken)
        {
            var flatcondtions = FlatRuleConditionFunc(newEntity.Conditions, newEntity).OrderBy(z => z.PropertyName).ToList();
            var updatedQueryExpr = (await GetOrderedExpression(GeneratingStringExpression(flatcondtions), cancellationToken));
            var operatorTypeEntity = (await _operatorTypesRepository.GetOperatorTypesAsync()).ToList();

            var isExistedRuleEntityForNewQueryExpr = await _ruleEntityRepository.GetRuleEntityByQueryExpression(dbEntity.EntityCode, dbEntity.EntityCategoryCode, updatedQueryExpr);
            if (dbEntity.QueryExpression != updatedQueryExpr &&
                isExistedRuleEntityForNewQueryExpr == null)
            {
                foreach (var conditionRuleItem in dbEntity.ConditionRulesEntity)
                {
                    var updateConditionItem = flatcondtions.FirstOrDefault(z => z.PropertyName == conditionRuleItem.PropertyName);
                    if (updateConditionItem != null)
                    {
                        if (!operatorTypeEntity.Any(operatiorTypeCodeItem => operatiorTypeCodeItem.OperatorTypeCode == updateConditionItem.OperatorTypeCode))
                            throw new ArgumentNullException();


                        var operatorTypeItem = operatorTypeEntity.FirstOrDefault(operatiorTypeCodeItem => operatiorTypeCodeItem.OperatorTypeCode == updateConditionItem.OperatorTypeCode);
                        conditionRuleItem.Value = updateConditionItem.Value;
                        conditionRuleItem.OperatorTypesEntity = operatorTypeItem;
                        conditionRuleItem.OperatorTypeCode = operatorTypeItem.OperatorTypeCode;
                    }
                }


                var flattedCondtions = FlatRuleConditionFunc(dbEntity.ConditionRulesEntity, dbEntity, false).ToList();
                var newQueryExpression = (await GetOrderedExpression(GeneratingStringExpression(flattedCondtions), cancellationToken));
                if (await _ruleEntityRepository.GetRuleEntityByQueryExpression(dbEntity.EntityCode, dbEntity.EntityCategoryCode, newQueryExpression) != null)
                    throw new Exception("Duplicated condition");
                dbEntity.QueryExpression = newQueryExpression;
                //update action rule properties value and conditions
            }
            else
            {

            }
        }


        public List<ConditionRuleEntity> FlatRuleConditionFunc(List<ConditionRuleEntity> conditionRuleEntities, RuleEntity ruleEntity, bool isForInsertOperation = true)
        {
            var result = FlatruleRecursiveFunc(conditionRuleEntities.Select(z => new ConditionRuleEntity
            {
                ConditionCode = z.ConditionCode,
                ConditionEntity = z.ConditionEntity,
                ConditionEntityId = z.ConditionEntityId,
                Conditions = isForInsertOperation == true ? z.Conditions : null,
                Id = z.Id,
                IsActive = z.IsActive,
                OperatorTypeCode = z.OperatorTypeCode,
                OperatorTypesEntity = z.OperatorTypesEntity,
                Parent = z.Parent,
                ParentId = z.ParentId,
                PropertyName = z.PropertyName,
                RuleEntity = ruleEntity,
                RuleEntityId = ruleEntity.Id,
                Value = z.Value,
            }).ToList()).OrderBy(z => z.PropertyName).ToList();
            result.ForEach(z => z.Conditions = null);
            return result;
        }

        private List<ConditionRuleEntity> FlatRuleConditionFunc(List<ConditionRuleEntity> conditionRuleEntities)
        {
            var result = new List<ConditionRuleEntity>();
            foreach (var item in conditionRuleEntities)
            {
                result.Add(item);
                if (item.Conditions != null && item.Conditions.Count > 0)
                    result.AddRange(FlatRuleConditionFunc(item.Conditions));
            }
            return result;
        }

        private List<ConditionRuleEntity> FlatruleRecursiveFunc(List<ConditionRuleEntity> conditionRuleEntities)
        {
            var result = new List<ConditionRuleEntity>();
            foreach (var item in conditionRuleEntities)
            {
                result.Add(item);
                if (item.Conditions != null && item.Conditions.Count > 0)
                    result.AddRange(FlatRuleConditionFunc(item.Conditions));
            }
            return result;
        }

        public async Task<string> GetOrderedExpression(string queryExpression, CancellationToken cancellationToken)
        {
            return CommonUtility.Base64Encode(queryExpression.Trim());
            //StringBuilder queryBuilder = new StringBuilder();
            //queryExpression.ToCharArray().Order().ToList().ForEach(t =>
            //{
            //    queryExpression = queryExpression + t;
            //    queryBuilder.Append(t);
            //});
            //return queryBuilder.ToString().Trim();
        }

        public async Task<string> GetOrderedExpression(string queryExpression)
        {
            return CommonUtility.Base64Encode(queryExpression.Trim());
            //StringBuilder queryBuilder = new StringBuilder();
            //queryExpression.ToCharArray().Order().ToList().ForEach(t =>
            //{
            //    queryExpression = queryExpression + t;
            //    queryBuilder.Append(t);
            //});
            //return queryBuilder.ToString().Trim();
        }


        public string GeneratingStringExpression(List<ConditionRuleEntity> conditionRuleEntities)
        {
            StringBuilder sb = new StringBuilder();
            var totalRecords = conditionRuleEntities.Count - 1;

            int currentIndex = 0;
            foreach (var conditionRuleEntity in conditionRuleEntities)
            {
                if (conditionRuleEntity.Conditions == null)
                    conditionRuleEntity.Conditions = new List<ConditionRuleEntity>();

                var conditionCode = "";
                if (conditionRuleEntity.ConditionCode != null)
                {
                    conditionCode = conditionRuleEntity.ConditionCode;
                }
                else
                {
                    conditionCode = (conditionRuleEntity.Conditions.Count > 0) ? "AND " : ((conditionRuleEntity.Conditions.Count == 0 && currentIndex != totalRecords) ? "AND " : "");

                }

                string generatedQuery = $"{conditionRuleEntity.PropertyName} {conditionRuleEntity.OperatorTypeCode} {conditionRuleEntity.Value} {conditionCode}";
                currentIndex++;

                sb.Append(generatedQuery);
                if (conditionRuleEntity.Conditions != null && conditionRuleEntity.Conditions.Count > 0)
                    sb.Append(GeneratingStringExpression(conditionRuleEntity.Conditions));
            }
            return sb.ToString().Trim();
        }
    }
}
