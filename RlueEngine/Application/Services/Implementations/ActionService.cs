using Newtonsoft.Json;
using RuleBuilderInfra.Application.Mapping;
using RuleBuilderInfra.Application.PresentationModels;
using RuleBuilderInfra.Application.Services.Contracts;
using RuleBuilderInfra.Domain.Entities;
using RuleBuilderInfra.Persistence;
using RuleBuilderInfra.Persistence.Repositories.Contracts;
using RuleBuilderInfra.Persistence.Repositories.Implementations;

namespace RuleBuilderInfra.Application.Services.Implementations
{
    public class ActionService : BaseService, IActionService
    {
        private readonly IActionEntityRepository _actionRepository;
        private readonly IActionRuleEntityRepository _actionRuleEntityRepository;
        private readonly IActionPropertiesEntityRepository _actionPropertiesEntityRepository;
        private readonly IActionRulePropertiesEntityRepository _actionRulePropertiesEntityRepository;
        private readonly ICategoryManagerService _categoryManagerService;
        private readonly IServiceProvider _serviceProvider;

        public ActionService(IRuleEngineUnitOfWork unitOfWork, IActionEntityRepository actionRepository,
                                                      IActionPropertiesEntityRepository actionPropertiesEntityRepository,
                                                      ICategoryManagerService categoryManagerService,
                                                      IActionRulePropertiesEntityRepository actionRulePropertiesEntityRepository,
                                                      IServiceProvider serviceProvider,
                                                      IActionRuleEntityRepository actionRuleEntityRepository) : base(unitOfWork)
        {
            _actionRepository = actionRepository;
            _actionPropertiesEntityRepository = actionPropertiesEntityRepository;
            _categoryManagerService = categoryManagerService;
            _actionRulePropertiesEntityRepository = actionRulePropertiesEntityRepository;
            _actionRuleEntityRepository = actionRuleEntityRepository;
            this._serviceProvider = serviceProvider;
        }

        public async Task<List<BusinessServiceModel>> GetActions()
        {
            var result = new List<BusinessServiceModel>();
            var actionEntities = await _actionRepository.GetAllAsync();
            result = ManuallMapping.Map(actionEntities);
            return result;
        }

        public void UpdateActions()
        {
            var actionEntities = _actionRepository.GetActiveActions();
            var runtimeActionEntities = _categoryManagerService.GetBusinessServices(this._serviceProvider);
            var newActionsNotInsertedInDatabase = runtimeActionEntities.Where(r =>
                                                                            !actionEntities.Any(e => e.ServiceName == r.ServiceName) &&
                                                                            !actionEntities.Any(e => e.CategoryService == r.CategoryService) &&
                                                                            !actionEntities.Any(e => e.ServiceAssembly == r.ServiceAssembly)).ToList();
            foreach (var newBusinessItem in newActionsNotInsertedInDatabase)
            {
                AddNewAction(newBusinessItem);
            }
            UpdateParams(actionEntities, runtimeActionEntities);
            RemoveParams(actionEntities, runtimeActionEntities);
            base.SaveChanges();
        }

        private void AddNewAction(BusinessServiceModel business)
        {
            var actionEntity = new ActionEntity();
            actionEntity.ServiceAssembly = business.ServiceAssembly;
            actionEntity.ServiceName = business.ServiceName;
            actionEntity.CategoryService = business.CategoryService;
            actionEntity.IsActive = true;
            var actionEntityAdded = _actionRepository.AddAsync(actionEntity);

            foreach (var param in business.InputParams)
            {
                var ActionPropertiesEntity = new ActionPropertiesEntity()
                {
                    ActionEntity = actionEntity,
                    PropertyName = param.PropertyName,
                    PropertyType = param.PropertyType,
                    IsActive = true
                };
                _actionPropertiesEntityRepository.AddAsync(ActionPropertiesEntity, actionEntity);
            }
        }

        private void UpdateParams(List<ActionEntity> actionEntities, List<BusinessServiceModel> services)
        {
            foreach (var actionEntity in actionEntities)
            {
                var pairedService = services.Where(t => t.ServiceName == actionEntity.ServiceName && actionEntity.ServiceAssembly == t.ServiceAssembly).FirstOrDefault();
                if (pairedService != null)
                {
                    foreach (var inputParam in pairedService.InputParams)
                    {
                        var selectedActionProperty = actionEntity.ActionPropertis.Where(t => t.PropertyName == inputParam.PropertyName && inputParam.PropertyType == t.PropertyType).FirstOrDefault();
                        if (selectedActionProperty == null)
                        {
                            _actionPropertiesEntityRepository.AddAsync(new ActionPropertiesEntity
                            {
                                ActionEntity = actionEntity,
                                IsActive = true,
                                PropertyName = inputParam.PropertyName,
                                PropertyType = inputParam.PropertyType,
                            }, actionEntity);
                        }
                    }
                }
            }
        }

        private void RemoveParams(List<ActionEntity> actionEntities, List<BusinessServiceModel> services)
        {
            foreach (var actionEntity in actionEntities)
            {
                var pairedService = services.Where(t => t.ServiceName == actionEntity.ServiceName && actionEntity.ServiceAssembly == t.ServiceAssembly).FirstOrDefault();
                if (pairedService != null)
                {
                    var allAvailableActionProperties = actionEntity.ActionPropertis;
                    foreach (var actionProperty in allAvailableActionProperties)
                    {
                        var selectedActionProperty = pairedService.InputParams.Where(t => t.PropertyName == actionProperty.PropertyName && actionProperty.PropertyType == t.PropertyType).FirstOrDefault();
                        if (selectedActionProperty == null)
                        {
                            _actionPropertiesEntityRepository.RemoveProperty(actionProperty);
                        }
                    }
                }
            }
        }

        public async Task<ActionEntity> AddActionAsync(RuleEntity ruleEntity)
        {
            try
            {
                var actionEntity = await _actionRepository.GetActionEntityByName(ruleEntity.ServiceName, ruleEntity.CategoryService);
                var actionRuleEntity = await this._actionRuleEntityRepository.AddActionRuleEntity(ruleEntity, actionEntity);

                Type inputBusinessModel = _categoryManagerService.GetInuptBusiness(this._serviceProvider, actionEntity.CategoryService, actionEntity.ServiceName);
                if (String.IsNullOrEmpty(ruleEntity.JsonValue))
                    return actionEntity;

                var inputModel = JsonConvert.DeserializeObject(ruleEntity.JsonValue, inputBusinessModel);
                foreach (var actionProperty in actionEntity.ActionPropertis)
                {
                    var value = inputModel.GetType().GetProperty(actionProperty.PropertyName);
                    _actionRulePropertiesEntityRepository.AddActionRuleEntity(actionRuleEntity, actionProperty, value.GetValue(inputModel).ToString());
                }
                return actionEntity;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task InsertScannedActions()
        {
            UpdateActions();
            if (_actionRepository.HasAny() == false)
            {
                var getAllBusinessServies = _categoryManagerService.GetBusinessServices(this._serviceProvider);
                foreach (var business in getAllBusinessServies)
                {
                    AddNewAction(business);
                }
            }
            base.SaveChanges();
        }

        public async Task UpdateActions(RuleEntity prevEntity, RuleEntity updatedEntity)
        {
            var actionEntity = await this._actionRepository.GetActionEntityByName(updatedEntity.ServiceName, updatedEntity.CategoryService);

            //Update All values for services and it's properties which priorly attached to this rule
            if (prevEntity.actionRuleEntities!.Any(z => z.ActionEntityID == actionEntity.Id) &&
                !String.IsNullOrEmpty(updatedEntity.JsonValue))
            {
                Type inputBusinessModel2 = _categoryManagerService.GetInuptBusiness(this._serviceProvider, actionEntity.CategoryService, actionEntity.ServiceName);
                var inputModel2 = JsonConvert.DeserializeObject(updatedEntity.JsonValue, inputBusinessModel2);
                var acionRuleEntities = prevEntity.actionRuleEntities.Where(z => z.ActionEntityID == actionEntity.Id && z.IsActive == true).SelectMany(z => z.actionRulePropertiesEntities).ToList();
                foreach (var actionRuleItem in acionRuleEntities)
                {
                    var propertyType = inputModel2!.GetType().GetProperty(actionRuleItem.ActionPropertyEntity.PropertyName);
                    if (actionRuleItem.ActionPropertyEntity.PropertyName == propertyType.Name)
                    {
                        actionRuleItem.Value = propertyType!.GetValue(inputModel2)!.ToString();
                    }
                }
            }
            //de-attach previous actionEnttity and re-attach a new service to it.
            else
            {
                prevEntity.actionRuleEntities!.ForEach((item) => item.IsActive = false);//Disable all previous functions
                var actionRuleEntity = await this._actionRuleEntityRepository.AddActionRuleEntity(prevEntity, actionEntity);
                Type inputBusinessModel = _categoryManagerService.GetInuptBusiness(this._serviceProvider, actionEntity.CategoryService, actionEntity.ServiceName);
                if (!string.IsNullOrEmpty(updatedEntity!.JsonValue))
                {
                    var inputModel = JsonConvert.DeserializeObject(updatedEntity!.JsonValue!, inputBusinessModel);
                    foreach (var actionProperty in actionEntity.ActionPropertis)
                    {
                        var value = inputModel!.GetType().GetProperty(actionProperty.PropertyName);
                        _actionRulePropertiesEntityRepository!.AddActionRuleEntity(actionRuleEntity!, actionProperty!, value!.GetValue(inputModel!)!.ToString());
                    }
                }
                else
                {

                }
            }
        }
    }
}
