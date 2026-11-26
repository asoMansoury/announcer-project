using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RuleBuilderInfra.Application.PresentationModels.BuisinessEngineModels;
using RuleBuilderInfra.Application.Services.Contracts;
using RuleBuilderInfra.Application.Services.Contracts.RuleEngineer;
using RuleBuilderInfra.Application.Services.Implementations.RuleEngineer;
using RuleBuilderInfra.Domain.Entities;
using RuleBuilderInfra.Persistence;
using RuleBuilderInfra.Persistence.Repositories.Contracts;
using System.Diagnostics;
using System.Reflection;

namespace RuleBuilderInfra.Application.Services
{
    public class BusinessServiceDescriptors<TContext> : ICallingBusinessServiceMediator<TContext> where TContext : DbContext
    {
        private readonly ICategoryManagerService _assemblyManagerService;
        private readonly IRuleManagerService _ruleManagerService;
        private readonly IScanEntitiesEngineService<TContext> _scanEntitiesEngineService;
        private readonly IActionEntityRepository _actionEntityRepository;

        public BusinessServiceDescriptors(ICategoryManagerService assemblyManagerService,   
                                          IActionEntityRepository actionEntityRepository,
                                            IRuleManagerService ruleManagerService,
                                            IScanEntitiesEngineService<TContext> scanEntitiesEngineService)
        {
            _assemblyManagerService = assemblyManagerService;
            _ruleManagerService = ruleManagerService;
            _scanEntitiesEngineService = scanEntitiesEngineService;
            this._actionEntityRepository = actionEntityRepository;
        }

        public void InvokeAsync(string categoryService, string serviceName,  string outputSearchJson, string inputParamsJson, IServiceProvider serviceProvider, params object[] objects)
        {
            object foundServiceInstance = _assemblyManagerService.GetSelectedServiceType(serviceProvider,categoryService, serviceName);
            Type inputBusinessModel = _assemblyManagerService.GetInuptBusiness(serviceProvider,categoryService, serviceName);
            var inputModel = JsonConvert.DeserializeObject(inputParamsJson, inputBusinessModel);
            var businessEngine = Activator.CreateInstance(foundServiceInstance.GetType(),serviceProvider);

            MethodInfo performAsyncLogicMethod = foundServiceInstance.GetType().GetMethod("PerformAsyncLogic", BindingFlags.NonPublic | BindingFlags.Instance);
            Task performAsyncLogicTask = (Task)performAsyncLogicMethod.Invoke(businessEngine, new[] { outputSearchJson, inputModel, objects });

        }

        public async Task<object> InvokeAsync(Int64 ruleEntityId,IServiceProvider serviceProvider, CancellationToken cancellationToken, params object[] objects)
        {
            object result = null;
            try
            {
                var ruleEntity = await _ruleManagerService.GetRuleEntityByIdAsync(ruleEntityId, cancellationToken);
                var actionRuleEntities = ruleEntity.actionRuleEntities.Where(t=>t.IsActive==true).ToList();
                var outputSearchJson = await this._scanEntitiesEngineService.GenerateQueryBuilder(ruleEntity, cancellationToken);
                var allActionEntites = await _actionEntityRepository.GetAllActionEntitiesByIds(ruleEntity.actionRuleEntities.Select(t => t.ActionEntityID).ToList());

                foreach (var actionRuleItem in actionRuleEntities)
                {
                    var selectedAction = allActionEntites.Where(t=>t.Id==actionRuleItem.ActionEntityID).First();
                    object foundServiceInstance1 = _assemblyManagerService.GetSelectedServiceType(serviceProvider,selectedAction.CategoryService, selectedAction.ServiceName);
                    Type inputBusinessModel1 = _assemblyManagerService.GetInuptBusiness(serviceProvider,selectedAction.CategoryService, selectedAction.ServiceName);
                    object instance = Activator.CreateInstance(inputBusinessModel1);

                    foreach (var actionPropertyItem in actionRuleItem.actionRulePropertiesEntities)
                    {
                        var selectedProperty = inputBusinessModel1.GetProperties().SingleOrDefault(item => item.Name == actionPropertyItem.ActionPropertyEntity.PropertyName);
                        var value = Convert.ChangeType(actionPropertyItem.Value, CommonUtility.LoadPrimitiveTypes(actionPropertyItem.ActionPropertyEntity.PropertyType));

                        inputBusinessModel1.GetProperty(actionPropertyItem.ActionPropertyEntity.PropertyName)!.SetValue(instance, value);
                    }
                    var businessEngine1 = Activator.CreateInstance(foundServiceInstance1.GetType(),serviceProvider);

                    MethodInfo performAsyncLogicMethod1 = foundServiceInstance1.GetType().GetMethod("InvokeAsync", BindingFlags.Public | BindingFlags.Instance);

                    var performAsyncLogicTas1k = (Task<object>)performAsyncLogicMethod1.Invoke(businessEngine1, new object[] { JsonConvert.SerializeObject(outputSearchJson), instance, objects });
                    result = await performAsyncLogicTas1k;
                }
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<object> InvokeAsync(Int64 ruleEntityId,object outputSearchJson, IServiceProvider serviceProvider, params object[] objects)
        {
            object result = null;
            try
            {
                var ruleEntity = await _ruleManagerService.GetRuleEntityByIdAsync(ruleEntityId);
                var actionRuleEntities = ruleEntity.actionRuleEntities.Where(t => t.IsActive == true).ToList();
                var allActionEntites = await _actionEntityRepository.GetAllActionEntitiesByIds(ruleEntity.actionRuleEntities.Select(t => t.ActionEntityID).ToList());

                foreach (var actionRuleItem in actionRuleEntities)
                {
                    var selectedAction = allActionEntites.Where(t => t.Id == actionRuleItem.ActionEntityID).First();
                    object foundServiceInstance1 = _assemblyManagerService.GetSelectedServiceType(serviceProvider, selectedAction.CategoryService, selectedAction.ServiceName);
                    Type inputBusinessModel1 = _assemblyManagerService.GetInuptBusiness(serviceProvider, selectedAction.CategoryService, selectedAction.ServiceName);
                    object instance = Activator.CreateInstance(inputBusinessModel1);

                    foreach (var actionPropertyItem in actionRuleItem.actionRulePropertiesEntities)
                    {
                        var selectedProperty = inputBusinessModel1.GetProperties().SingleOrDefault(item => item.Name == actionPropertyItem.ActionPropertyEntity.PropertyName);
                        var value = Convert.ChangeType(actionPropertyItem.Value, CommonUtility.LoadPrimitiveTypes(actionPropertyItem.ActionPropertyEntity.PropertyType));

                        inputBusinessModel1.GetProperty(actionPropertyItem.ActionPropertyEntity.PropertyName)!.SetValue(instance, value);
                    }
                    var businessEngine1 = Activator.CreateInstance(foundServiceInstance1.GetType(), serviceProvider);

                    MethodInfo performAsyncLogicMethod1 = foundServiceInstance1.GetType().GetMethod("InvokeAsync", BindingFlags.Public | BindingFlags.Instance);

                    var performAsyncLogicTas1k = (Task<object>)performAsyncLogicMethod1.Invoke(businessEngine1, new object[] { JsonConvert.SerializeObject(outputSearchJson), instance, objects });
                    result = await performAsyncLogicTas1k;
                }
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<object> InvokeAsync(Int64 ruleEntityId, IServiceProvider serviceProvider, params object[] objects)
        {
            object result = null;
            try
            {
                var ruleEntity = await _ruleManagerService.GetRuleEntityByIdAsync(ruleEntityId);
                var actionRuleEntities = ruleEntity.actionRuleEntities.Where(t => t.IsActive == true).ToList();
                var outputSearchJson = await this._scanEntitiesEngineService.GenerateQueryBuilder(ruleEntity);
                var allActionEntites = await _actionEntityRepository.GetAllActionEntitiesByIds(ruleEntity.actionRuleEntities.Select(t => t.ActionEntityID).ToList());

                foreach (var actionRuleItem in actionRuleEntities)
                {
                    var selectedAction = allActionEntites.Where(t => t.Id == actionRuleItem.ActionEntityID).First();
                    object foundServiceInstance1 = _assemblyManagerService.GetSelectedServiceType(serviceProvider, selectedAction.CategoryService, selectedAction.ServiceName);
                    Type inputBusinessModel1 = _assemblyManagerService.GetInuptBusiness(serviceProvider, selectedAction.CategoryService, selectedAction.ServiceName);
                    object instance = Activator.CreateInstance(inputBusinessModel1);

                    foreach (var actionPropertyItem in actionRuleItem.actionRulePropertiesEntities)
                    {
                        var selectedProperty = inputBusinessModel1.GetProperties().SingleOrDefault(item => item.Name == actionPropertyItem.ActionPropertyEntity.PropertyName);
                        var value = Convert.ChangeType(actionPropertyItem.Value, CommonUtility.LoadPrimitiveTypes(actionPropertyItem.ActionPropertyEntity.PropertyType));

                        inputBusinessModel1.GetProperty(actionPropertyItem.ActionPropertyEntity.PropertyName)!.SetValue(instance, value);
                    }
                    var businessEngine1 = Activator.CreateInstance(foundServiceInstance1.GetType(), serviceProvider);

                    MethodInfo performAsyncLogicMethod1 = foundServiceInstance1.GetType().GetMethod("InvokeAsync", BindingFlags.Public | BindingFlags.Instance);

                    var performAsyncLogicTas1k = (Task<object>)performAsyncLogicMethod1.Invoke(businessEngine1, new object[] { JsonConvert.SerializeObject(outputSearchJson), instance, objects });
                    result = await performAsyncLogicTas1k;
                }
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }



        public async Task<object> InvokeAsync(RuleEntity ruleEntity, IServiceProvider serviceProvider, CancellationToken cancellationToken, params object[] objects)
        {
            object result = null;
            try
            {
                var outputSearchJson = await this._scanEntitiesEngineService.GenerateQueryBuilder(ruleEntity, cancellationToken);
                var allActionEntites = await _actionEntityRepository.GetAllActionEntitiesByIds(ruleEntity.actionRuleEntities.Select(t => t.ActionEntityID).ToList());
                var actionRuleEntities = ruleEntity.actionRuleEntities.Where(t => t.IsActive == true).ToList();
                foreach (var actionRuleItem in actionRuleEntities)
                {
                    var selectedAction = allActionEntites.Where(t => t.Id == actionRuleItem.ActionEntityID).First();
                    object foundServiceInstance1 = _assemblyManagerService.GetSelectedServiceType(serviceProvider, selectedAction.CategoryService, selectedAction.ServiceName);
                    Type inputBusinessModel1 = _assemblyManagerService.GetInuptBusiness(serviceProvider, selectedAction.CategoryService, selectedAction.ServiceName);
                    object instance = Activator.CreateInstance(inputBusinessModel1);

                    foreach (var actionPropertyItem in actionRuleItem.actionRulePropertiesEntities)
                    {
                        var selectedProperty = inputBusinessModel1.GetProperties().SingleOrDefault(item => item.Name == actionPropertyItem.ActionPropertyEntity.PropertyName);
                        var value = Convert.ChangeType(actionPropertyItem.Value, CommonUtility.LoadPrimitiveTypes(actionPropertyItem.ActionPropertyEntity.PropertyType));

                        inputBusinessModel1.GetProperty(actionPropertyItem.ActionPropertyEntity.PropertyName)!.SetValue(instance, value);
                    }
                    var businessEngine1 = Activator.CreateInstance(foundServiceInstance1.GetType(), serviceProvider);

                    MethodInfo performAsyncLogicMethod1 = foundServiceInstance1.GetType().GetMethod("InvokeAsync", BindingFlags.Public | BindingFlags.Instance);

                    var performAsyncLogicTas1k = (Task<object>)performAsyncLogicMethod1.Invoke(businessEngine1, new object[] { JsonConvert.SerializeObject(outputSearchJson), instance, objects });
                    result = await performAsyncLogicTas1k;
                }
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public async Task<object> InvokeAsync(RuleEntity ruleEntity,object outputSearchJson, IServiceProvider serviceProvider, CancellationToken cancellationToken, params object[] objects)
        {
            object result = null;
            try
            {
                var allActionEntites = await _actionEntityRepository.GetAllActionEntitiesByIds(ruleEntity.actionRuleEntities.Select(t => t.ActionEntityID).ToList());
                var actionRuleEntities = ruleEntity.actionRuleEntities.Where(t => t.IsActive == true).ToList();

                foreach (var actionRuleItem in actionRuleEntities)
                {
                    var selectedAction = allActionEntites.Where(t => t.Id == actionRuleItem.ActionEntityID).First();
                    object foundServiceInstance1 = _assemblyManagerService.GetSelectedServiceType(serviceProvider, selectedAction.CategoryService, selectedAction.ServiceName);
                    Type inputBusinessModel1 = _assemblyManagerService.GetInuptBusiness(serviceProvider, selectedAction.CategoryService, selectedAction.ServiceName);
                    object instance = Activator.CreateInstance(inputBusinessModel1);

                    foreach (var actionPropertyItem in actionRuleItem.actionRulePropertiesEntities)
                    {
                        var selectedProperty = inputBusinessModel1.GetProperties().SingleOrDefault(item => item.Name == actionPropertyItem.ActionPropertyEntity.PropertyName);
                        var value = Convert.ChangeType(actionPropertyItem.Value, CommonUtility.LoadPrimitiveTypes(actionPropertyItem.ActionPropertyEntity.PropertyType));

                        inputBusinessModel1.GetProperty(actionPropertyItem.ActionPropertyEntity.PropertyName)!.SetValue(instance, value);
                    }
                    var businessEngine1 = Activator.CreateInstance(foundServiceInstance1.GetType(), serviceProvider);

                    MethodInfo performAsyncLogicMethod1 = foundServiceInstance1.GetType().GetMethod("InvokeAsync", BindingFlags.Public | BindingFlags.Instance);

                    var performAsyncLogicTas1k = (Task<object>)performAsyncLogicMethod1.Invoke(businessEngine1, new object[] { JsonConvert.SerializeObject(outputSearchJson), instance, objects });
                    result = await performAsyncLogicTas1k;
                }
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<object> InvokeAsync(RuleEntity ruleEntity,  IServiceProvider serviceProvider, params object[] objects)
        {
            object result = null;
            try
            {
                var allActionEntites = ruleEntity.actionRuleEntities.Select(t => t.ActionEntity).ToList();
                var actionRuleEntities = ruleEntity.actionRuleEntities.Where(t => t.IsActive == true).ToList();

                foreach (var actionRuleItem in actionRuleEntities)
                {
                    var selectedAction = allActionEntites.Where(t => t.Id == actionRuleItem.ActionEntityID).First();
                    object foundServiceInstance1 = _assemblyManagerService.GetSelectedServiceType(serviceProvider, selectedAction.CategoryService, selectedAction.ServiceName);
                    Type inputBusinessModel1 = _assemblyManagerService.GetInuptBusiness(serviceProvider, selectedAction.CategoryService, selectedAction.ServiceName);
                    object instance = Activator.CreateInstance(inputBusinessModel1);

                    foreach (var actionPropertyItem in actionRuleItem.actionRulePropertiesEntities)
                    {
                        var selectedProperty = inputBusinessModel1.GetProperties().SingleOrDefault(item => item.Name == actionPropertyItem.ActionPropertyEntity.PropertyName);
                        var value = Convert.ChangeType(actionPropertyItem.Value, CommonUtility.LoadPrimitiveTypes(actionPropertyItem.ActionPropertyEntity.PropertyType));

                        inputBusinessModel1.GetProperty(actionPropertyItem.ActionPropertyEntity.PropertyName)!.SetValue(instance, value);
                    }
                    var businessEngine1 = Activator.CreateInstance(foundServiceInstance1.GetType(), serviceProvider);

                    MethodInfo performAsyncLogicMethod1 = foundServiceInstance1.GetType().GetMethod("InvokeAsync", BindingFlags.Public | BindingFlags.Instance);

                    var performAsyncLogicTas1k = (Task<object>)performAsyncLogicMethod1.Invoke(businessEngine1, new object[] { JsonConvert.SerializeObject(String.Empty), instance, objects });
                    result = await performAsyncLogicTas1k;
                }
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public void InvokeFromDatabaseAsync(string categoryService, string serviceName, string outputSearchJson, string inputParamsJson)
        {


        }
    }
}
