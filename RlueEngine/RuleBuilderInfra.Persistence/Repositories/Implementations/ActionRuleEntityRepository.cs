using RuleBuilderInfra.Domain.Entities;
using RuleBuilderInfra.Persistence.Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Persistence.Repositories.Implementations
{
    public class ActionRuleEntityRepository : BaseRepository, IActionRuleEntityRepository
    {
        public ActionRuleEntityRepository(RuleEngineContext ruleEngineContext) : base(ruleEngineContext)
        {
        }

        public async Task<ActionRuleEntity> AddActionRuleEntity(RuleEntity RuleEntity, ActionEntity actionEntity)
        {
            ActionRuleEntity entity = new ActionRuleEntity();
            entity.RuleEntity = RuleEntity;
            entity.ActionEntity = actionEntity;
            entity.IsActive = true;
            _dbContext.Set<ActionRuleEntity>().AddAsync(entity);
            return entity;
        }

        public Task DeleteActionByRuleID(long RuleID)
        {
            var actions = _dbContext.ActionRuleEntities.Where(t=>t.RuleEntityID==RuleID && t.IsActive==true).ToList();
            foreach (var action in actions)
            {
                action.IsActive = false;
            }

            return Task.CompletedTask;  
        }
    }

    
}
