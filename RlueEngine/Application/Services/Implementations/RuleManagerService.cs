
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RuleBuilderInfra.Application.Services.Contracts;
using RuleBuilderInfra.Domain.Entities;
using RuleBuilderInfra.Persistence;
using RuleBuilderInfra.Persistence.Repositories.Contracts;
using RuleBuilderInfra.Persistence.Repositories.Implementations;
using RuleBuilderInfra.Persistence.Repositories.Implementations.RuleEntityService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace RuleBuilderInfra.Application.Services.Implementations
{
    public class RuleManagerService : BaseService, IRuleManagerService
    {
        private readonly IRuleEntityRepository _ruleEntityRepository;
        private readonly IActionRuleEntityRepository _actionRuleEntityRepository;
        private readonly ICategoryManagerService _categoryManagerService;
        private readonly IActionService _actionService;
        private readonly IConditionRepository _conditionRepository;
        private readonly IConditionService _conditionService;
        private readonly RuleEngineContext _context;
        public RuleManagerService(IRuleEngineUnitOfWork unitOfWork,
                                   IActionRuleEntityRepository actionRuleEntityRepository,
                                  IRuleEntityRepository ruleEntityRepository,
                                  RuleEngineContext context,
                                  ICategoryManagerService categoryManagerService,
                                  IConditionRepository conditionRepository,
                                  IActionService actionService,
                                  IConditionService conditionService) : base(unitOfWork)
        {
            _ruleEntityRepository = ruleEntityRepository;
            _actionRuleEntityRepository = actionRuleEntityRepository;
            this._ruleEntityRepository = ruleEntityRepository;
            this._categoryManagerService = categoryManagerService;
            this._conditionRepository = conditionRepository;
            _actionService = actionService;
            _conditionService = conditionService;
            this._context = context;    
        }

        public async Task AddNewRuleAsync(RuleEntity ruleEntity, CancellationToken cancellationToken)
        {
            try
            {

                ruleEntity.Id = 0;
                var added = _unitOfWork.GetAllAddedEntities();
                _unitOfWork.Clear();
                var condtions = await _conditionRepository.GetAllConditions();
                var entity = await _ruleEntityRepository.AddAsync(ruleEntity);
                ruleEntity.ConditionRulesEntity = entity.Conditions;
                SetCondtionEntityToRuleCondtions(entity.Conditions, condtions);
                await _actionService.AddActionAsync(ruleEntity);
                var flattedCondtions = this._conditionService.FlatRuleConditionFunc(entity.Conditions, entity).ToList();
                var generateUniqueQuery = await this._conditionService.GetOrderedExpression(this._conditionService.GeneratingStringExpression(flattedCondtions), cancellationToken);
                if ((await _ruleEntityRepository.GetRuleEntityByQueryExpression(ruleEntity.EntityCode, ruleEntity.EntityCategoryCode, generateUniqueQuery)) != null)
                {
                    throw new Exception("Duplicated condition");
                }
                entity.QueryExpression = generateUniqueQuery;
                _unitOfWork.CommitToDatabase();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public async Task<RuleEntity> AddNewRuleNotSavingAsync(RuleEntity ruleEntity, CancellationToken cancellationToken)
        {
            try
            {
                ruleEntity.Id = 0;

                var condtions = await _conditionRepository.GetAllConditions();
                var entity = await _ruleEntityRepository.AddAsync(ruleEntity);
                ruleEntity.ConditionRulesEntity = entity.Conditions;
                SetCondtionEntityToRuleCondtions(entity.Conditions, condtions);

                var flattedCondtions = this._conditionService.FlatRuleConditionFunc(entity.Conditions, entity).ToList();
                var generateUniqueQuery = await this._conditionService.GetOrderedExpression(this._conditionService.GeneratingStringExpression(flattedCondtions), cancellationToken);
                if ((await _ruleEntityRepository.GetRuleEntityByQueryExpression(ruleEntity.EntityCode, ruleEntity.EntityCategoryCode, generateUniqueQuery)) != null)
                {
                    throw new Exception("Duplicated condition");
                }
                entity.QueryExpression = generateUniqueQuery;
                _unitOfWork.CommitToDatabase();
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return ruleEntity;
        }

        public async Task UpdateRuleAsync(RuleEntity updatedEntity, CancellationToken cancellationToken)
        {
            try
            {

                _unitOfWork.Clear();

                var prevEntity = (await _ruleEntityRepository.GetRuleEntityByIdAsync(updatedEntity.Id));


                await _ruleEntityRepository.UpdateAsync(prevEntity, updatedEntity);
                //Update Rule Entity

                await _actionService.UpdateActions(prevEntity, updatedEntity);
                //Update Actions params

                await _conditionService.UpdateCondition(prevEntity, updatedEntity, cancellationToken);
                //Update condtion value's



                _unitOfWork.CommitToDatabase();

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        private void SetCondtionEntityToRuleCondtions(List<ConditionRuleEntity> conditionRuleEntities, List<ConditionEntity> conditionEntities)
        {
            var selectedCondtion = conditionEntities.FirstOrDefault();
            foreach (var conditionItem in conditionRuleEntities)
            {
                conditionItem.ConditionEntity = selectedCondtion;
                if (conditionItem.Conditions != null && conditionItem.Conditions.Count > 0)
                    SetCondtionEntityToRuleCondtions(conditionItem.Conditions, conditionEntities);
            }

        }

        public async Task<List<RuleEntity>> GetAll(CancellationToken cancellationToken)
        {
            var ruleEntities = await _ruleEntityRepository.GetAllAsync();
            return ruleEntities;
        }

        public async Task<IEnumerable<RuleEntity>> GetAllRulesAsync(CancellationToken cancellationToken)
        {
            var rules = await _ruleEntityRepository.GetAllAsync(); ;
            rules.AsParallel().ForAll((item) =>
            {
                item.RuleExpression = this._conditionService.GeneratingStringExpression(item.Conditions.Where(z => z.Parent == null).ToList());
                item.Conditions = null;
            });
            return rules;
        }

        public async Task<RuleEntity> GetRuleEntityByIdAsync(Int64 id, CancellationToken cancellationToken)
        {
            return await _ruleEntityRepository.GetRuleEntityByIdAsync(id);
        }

        public async Task<RuleEntity> GetRuleEntityByIdAsync(Int64 id)
        {
            return await _ruleEntityRepository.GetRuleEntityByIdAsync(id);
        }


        public async Task<bool> DeleteRule(Int64 ruleEntityID, CancellationToken cancellationToken)
        {
            try
            {
                _unitOfWork.Clear();

                var entity = (await _ruleEntityRepository.Where(z => z.Id == ruleEntityID && z.IsActive == true)).Single();

                await _conditionRepository.DeleteConditionsByRuleId(entity.Id);

                await _actionRuleEntityRepository.DeleteActionByRuleID(entity.Id);

                entity.QueryExpression = string.Empty;
                await _ruleEntityRepository.DeleteRule(entity);
                _unitOfWork.CommitToDatabase();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return true;
        }

        public async Task<bool> CheckIsExistedRuleAsync(RuleEntity ruleEntity, CancellationToken cancellationToken)
        {
            try
            {
                ruleEntity.Id = 0;
                var condtions = await _conditionRepository.GetAllConditions();
                var entity = await _ruleEntityRepository.AddAsync(ruleEntity);
                ruleEntity.ConditionRulesEntity = entity.Conditions;
                SetCondtionEntityToRuleCondtions(entity.Conditions, condtions);
                var flattedCondtions = this._conditionService.FlatRuleConditionFunc(entity.Conditions, entity).ToList();
                var generateUniqueQuery = await this._conditionService.GetOrderedExpression(this._conditionService.GeneratingStringExpression(flattedCondtions), cancellationToken);
                if ((await _ruleEntityRepository.GetRuleEntityByQueryExpression(ruleEntity.EntityCode, ruleEntity.EntityCategoryCode, generateUniqueQuery)) != null)
                    return false;
                entity.QueryExpression = generateUniqueQuery;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return true;
        }

        public async Task<RuleEntity> GetRuleIdByConditionsRuleAsync(RuleEntity ruleEntity, CancellationToken cancellationToken)
        {
            try
            {
                ruleEntity.Id = 0;
                var condtions = await _conditionRepository.GetAllConditions();
                var entity = await _ruleEntityRepository.AddAsync(ruleEntity);
                ruleEntity.ConditionRulesEntity = entity.Conditions;
                SetCondtionEntityToRuleCondtions(entity.Conditions, condtions);
                var flattedCondtions = this._conditionService.FlatRuleConditionFunc(entity.Conditions, entity).ToList();
                var generateUniqueQuery = await this._conditionService.GetOrderedExpression(this._conditionService.GeneratingStringExpression(flattedCondtions), cancellationToken);
                var rulEntity = (await _ruleEntityRepository.GetRuleEntityByQueryExpression(ruleEntity.EntityCode, ruleEntity.EntityCategoryCode, generateUniqueQuery));
                if (rulEntity != null)
                    return rulEntity;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return null;
        }


        public async Task<RuleEntity> GetRuleIdByConditionsRuleAsync(RuleEntity ruleEntity)
        {
            try
            {
                ruleEntity.Id = 0;
                var condtions = await _conditionRepository.GetAllConditions();
                var entity = await _ruleEntityRepository.AddAsync(ruleEntity);
                ruleEntity.ConditionRulesEntity = entity.Conditions;
                SetCondtionEntityToRuleCondtions(entity.Conditions, condtions);
                var flattedCondtions = this._conditionService.FlatRuleConditionFunc(entity.Conditions, entity).ToList();
                var generateUniqueQuery = await this._conditionService.GetOrderedExpression(this._conditionService.GeneratingStringExpression(flattedCondtions));
                var rulEntity = (await _ruleEntityRepository.GetRuleEntityByQueryExpression(ruleEntity.EntityCode, ruleEntity.EntityCategoryCode, generateUniqueQuery));
                if (rulEntity != null)
                    return rulEntity;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return null;
        }

        public async Task<Dictionary<string, string>> GetRuleArguments(object obj,string EntityCode, string EntityCategoryCode,CancellationToken cancellationToken)
        {
            var generatedQuery = await this._conditionService.GetOrderedExpression(CommonUtility.GeneratingQuery(obj), cancellationToken);
            var ruleEntity =await _ruleEntityRepository.GetRuleEntityByQueryExpression(EntityCode,EntityCategoryCode,generatedQuery);
            Dictionary<string, string> result = new Dictionary<string, string>();
            //var ruleEntity = await _ruleEntityRepository.GetRuleEntityByQueryExpressionWithActionRuleValues(EntityCode, EntityCategoryCode, generatedQuery);
            var actionRuleEntities = _context.ActionRuleEntities.Where(t => t.RuleEntityID == ruleEntity.Id).ToList();
            var actionRuleProperties = _context.ActionRulePropertiesEntities
                                                  .Where(t => actionRuleEntities.Select(t => t.Id).ToList().Contains(t.ActionRuleEntityId))
                                                  .ToList();
            foreach (var actionRuleProperty in actionRuleProperties)
            {
                var actionProperty = _context.ActionPropertisEntities.FirstOrDefault(t => t.Id == actionRuleProperty.ActionPropertyEntityId);
                result.Add(actionProperty.PropertyName,
                                                    actionRuleProperty.Value);
            }

            return result;
        }

        public async Task<Dictionary<string, string>> GetRuleArguments(RuleEntity ruleTntity, CancellationToken cancellationToken)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            //var ruleEntity = await _ruleEntityRepository.GetRuleEntityByQueryExpressionWithActionRuleValues(EntityCode, EntityCategoryCode, generatedQuery);
            var actionRuleEntities = _context.ActionRuleEntities.Where(t => t.RuleEntityID == ruleTntity.Id).ToList();
            var actionRuleProperties = _context.ActionRulePropertiesEntities
                                                  .Where(t => actionRuleEntities.Select(t => t.Id).ToList().Contains(t.ActionRuleEntityId))
                                                  .ToList();
            foreach (var actionRuleProperty in actionRuleProperties)
            {
                var actionProperty = _context.ActionPropertisEntities.FirstOrDefault(t => t.Id == actionRuleProperty.ActionPropertyEntityId);
                result.Add(actionProperty.PropertyName,
                                                    actionRuleProperty.Value);
            }

            return result;
        }

    }
}
