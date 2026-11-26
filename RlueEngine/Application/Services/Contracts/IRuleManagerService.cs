using RuleBuilderInfra.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Application.Services.Contracts
{
    public interface IRuleManagerService
    {
        Task AddNewRuleAsync(RuleEntity ruleEntity, CancellationToken cancellationToken);

        Task<bool> CheckIsExistedRuleAsync(RuleEntity ruleEntity, CancellationToken cancellationToken);

        Task<RuleEntity> GetRuleIdByConditionsRuleAsync(RuleEntity ruleEntity, CancellationToken cancellationToken);

        Task<RuleEntity> GetRuleIdByConditionsRuleAsync(RuleEntity ruleEntity);
        Task<RuleEntity> AddNewRuleNotSavingAsync(RuleEntity ruleEntity, CancellationToken cancellationToken);

        Task UpdateRuleAsync(RuleEntity ruleEntity, CancellationToken cancellationToken);
        Task<IEnumerable<RuleEntity>> GetAllRulesAsync( CancellationToken cancellationToken);
        Task<List<RuleEntity>> GetAll(CancellationToken cancellationToken);
        Task<RuleEntity> GetRuleEntityByIdAsync(Int64 id, CancellationToken cancellationToken);

        Task<RuleEntity> GetRuleEntityByIdAsync(Int64 id);

        Task<bool> DeleteRule(Int64 ruleEntityID, CancellationToken cancellationToken);
        Task<Dictionary<string, string>> GetRuleArguments(object obj, string EntityCode, string EntityCategoryCode, CancellationToken cancellationToken);
        Task<Dictionary<string, string>> GetRuleArguments(RuleEntity ruleTntity, CancellationToken cancellationToken);
    }
}
