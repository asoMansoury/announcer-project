using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Newtonsoft.Json;
using RuleBuilderInfra.Domain.Entities;
using RuleBuilderInfra.Persistence.Repositories.Contracts;
using RuleBuilderInfra.Persistence.Repositories.Implementations.RuleEntityService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Persistence.Repositories.Implementations
{
    public class RuleEntityRepository : BaseRepository, IRuleEntityRepository
    {
        public RuleEntityRepository(RuleEngineContext ruleEngineContext) : base(ruleEngineContext)
        {

        }

        public async Task<RuleEntity> AddAsync(RuleEntity entity)
        {
            entity.Id = 0;
            entity.IsActive = true;
            SetRuleEntityToChilds(entity.Conditions, entity);
            _dbContext.Add(entity);
            return entity;
        }

        public async void SetRuleEntityToChilds(List<ConditionRuleEntity> conditionRuleEntities, RuleEntity ruleEntity)
        {
            foreach (var conditionRuleEntity in conditionRuleEntities)
            {
                conditionRuleEntity.Id = 0;
                conditionRuleEntity.RuleEntity = ruleEntity;
                conditionRuleEntity.IsActive = true;
                if (conditionRuleEntity.Conditions != null && conditionRuleEntity.Conditions.Count > 0)
                    SetRuleEntityToChilds(conditionRuleEntity.Conditions, ruleEntity);
            }
        }


        public async Task<List<RuleEntity>> GetAllAsync()
        {
            var entities = _dbContext.RuleEntities
                .Where(z => z.IsActive == true)
                .Include(item => item.ConditionRulesEntity).ToList();

            entities.ForEach(item =>
            {
                item.Conditions = item.ConditionRulesEntity.Select(item => new ConditionRuleEntity
                {
                    ConditionCode = item.ConditionCode,
                    Id = item.Id,
                    Conditions = item.Conditions,
                    OperatorTypeCode = item.OperatorTypeCode,
                    Parent = item.Parent,
                    ParentId = item.ParentId,
                    PropertyName = item.PropertyName,
                    Value = item.Value
                }).ToList();
            });
            return entities;
        }

        public Task<RuleEntity> GetRuleEntityByComparingObject(List<ConditionRuleEntity> conditionRuleEntities)
        {
            throw new NotImplementedException();
        }

        public async Task<RuleEntity> GetRuleEntityByIdAsync(Int64 id)
        {
            var entity = _dbContext.RuleEntities.Where(z => z.IsActive == true)
                        .Include(item => item.ConditionRulesEntity)
                            .ThenInclude(z => z.ConditionEntity)
                        .Include(item => item.actionRuleEntities.Where(actionRule => actionRule.IsActive == true))
                                .ThenInclude(actionEntity => actionEntity.actionRulePropertiesEntities)
                                .ThenInclude(actionEntity => actionEntity.ActionPropertyEntity)
                                .ThenInclude(actionEntity => actionEntity.ActionEntity)

                        .SingleOrDefault(z => z.Id == id)!;
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));
            entity.Conditions = entity.ConditionRulesEntity;
            return entity;
        }

        public async Task<List<RuleEntity>> GetRuleEntityByIdAsync(List<Int64> id)
        {
            var entity = _dbContext.RuleEntities.Where(z => z.IsActive == true&& id.Contains(z.Id))
                        .Include(item => item.ConditionRulesEntity)
                            .ThenInclude(z => z.ConditionEntity)
                        .Include(item => item.actionRuleEntities.Where(actionRule => actionRule.IsActive == true))
                                .ThenInclude(actionEntity => actionEntity.actionRulePropertiesEntities)
                                .ThenInclude(actionEntity => actionEntity.ActionPropertyEntity)
                                .ThenInclude(actionEntity => actionEntity.ActionEntity)

                        .ToList();

            foreach (var item in entity)
            {
                item.Conditions = item.ConditionRulesEntity;
            }
            return entity;
        }

        public async Task<RuleEntity> GetRuleEntityByQueryExpression(string EntityCode, string EntityCategorCode, string queryExpression)
        {
            var entity = await _dbContext.RuleEntities
                .Where(z => z.IsActive == true && z.EntityCode == EntityCode && z.EntityCategoryCode == EntityCategorCode)
                .Include(z => z.actionRuleEntities.Where(t => t.IsActive == true))
                    .ThenInclude(actionRule => actionRule.ActionEntity)
                .Include(z => z.actionRuleEntities.Where(t => t.IsActive == true))
                    .ThenInclude(actionRule => actionRule.actionRulePropertiesEntities)
                    .ThenInclude(t => t.ActionPropertyEntity)
                .Include(z => z.ConditionRulesEntity)
                .SingleOrDefaultAsync(item => item!.QueryExpression == queryExpression);

            return entity;
        }


        public async Task<RuleEntity> GetRuleEntityByQueryExpressionWithActionRuleValues(string EntityCode, string EntityCategorCode, string queryExpression)
        {
            var entity = _dbContext.RuleEntities
                    .Where(z => z.IsActive == true && z.EntityCode == EntityCode && z.EntityCategoryCode == EntityCategorCode)
                    .Include(z => z.actionRuleEntities.Where(t => t.IsActive == true))
                        .ThenInclude(actionRule => actionRule.actionRulePropertiesEntities)
                        .ThenInclude(t=>t.ActionPropertyEntity)
                    .Include(z => z.actionRuleEntities.Where(t => t.IsActive == true))
                        .ThenInclude(actionRule => actionRule.ActionEntity)
                    .Include(z => z.ConditionRulesEntity)
                .SingleOrDefault(item => item!.QueryExpression == queryExpression);
            return entity;
        }

        public async Task<List<RuleEntity>> GetRuleEntityByQueryExpressionWithActionRuleValues(string EntityCode, string EntityCategorCode, List<string> queryExpression)
        {
            var entity = _dbContext.RuleEntities.Where(item => queryExpression.Contains(item!.QueryExpression))
                    .Where(z => z.IsActive == true && z.EntityCode == EntityCode && z.EntityCategoryCode == EntityCategorCode)
                    .Include(z => z.actionRuleEntities.Where(t => t.IsActive == true))
                        .ThenInclude(actionRule => actionRule.actionRulePropertiesEntities)
                        .ThenInclude(t => t.ActionPropertyEntity)
                    .Include(z => z.actionRuleEntities.Where(t => t.IsActive == true))
                        .ThenInclude(actionRule => actionRule.ActionEntity)
                    .Include(z => z.ConditionRulesEntity)
                .ToList();
            return entity;
        }

        public async Task<IQueryable<RuleEntity>> Where(Func<RuleEntity, bool> predicate)
        {
            var entities = _dbContext.RuleEntities.Where(predicate).AsQueryable();
            return entities;
        }

        public async Task<RuleEntity> DeleteRule(RuleEntity entity)
        {
            entity.IsActive = false;
            return entity;
        }

        public async Task<RuleEntity> UpdateAsync(RuleEntity prevEntity, RuleEntity newEntity)
        {
            prevEntity.RuleName = newEntity.RuleName;
            return prevEntity;
        }

        public async Task<RuleEntity> UnattachedRule(RuleEntity entity)
        {
            _dbContext.Entry(entity).State = EntityState.Detached;
            return entity;
        }
    }
}


