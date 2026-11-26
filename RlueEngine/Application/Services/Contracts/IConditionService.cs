using RuleBuilderInfra.Application.PresentationModels;
using RuleBuilderInfra.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Application.Services.Contracts
{
    public interface IConditionService
    {
        Task<List<ConditionEntity>> GetConditionEntitiesAsync();
        Task<List<ConditionEntity>> GetCondifitionEntityByCodeAsync();
        Task UpdateCondition(RuleEntity dbEntity, RuleEntity newEntity, CancellationToken cancellationToken);
        Task<string> GetOrderedExpression(string queryExpression, CancellationToken cancellationToken);
        Task<string> GetOrderedExpression(string queryExpression);
        string GeneratingStringExpression(List<ConditionRuleEntity> conditionRuleEntities);
        List<ConditionRuleEntity> FlatRuleConditionFunc(List<ConditionRuleEntity> conditionRuleEntities, RuleEntity ruleEntity, bool isForInsertOperation = true);
    }
}
