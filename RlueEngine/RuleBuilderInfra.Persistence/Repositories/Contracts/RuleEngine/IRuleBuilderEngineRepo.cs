using RuleBuilderInfra.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Persistence.Repositories.Contracts.RuleEngine
{
    public interface IRuleBuilderEngineRepo<T>
    {
        Func<T, bool> GenerateQueryBuilder(RuleEntity ruleEntity);
        Func<T, bool> GenerateQueryBuilder(Assembly assembly,RuleEntity ruleEntity);
    }
}
