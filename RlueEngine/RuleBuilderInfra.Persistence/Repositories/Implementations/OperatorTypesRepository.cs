using RuleBuilderInfra.Domain.Entities;
using RuleBuilderInfra.Persistence.Repositories.Contracts;

namespace RuleBuilderInfra.Persistence.Repositories.Implementations
{
    public class OperatorTypesRepository : BaseRepository, IOperatorTypesRepository
    {
        public OperatorTypesRepository(RuleEngineContext ruleEngineContext) : base(ruleEngineContext)
        {
        }

        public async Task<IQueryable<OperatorTypesEntity>> GetOperatorTypesAsync()
        {
            try
            {
                return _dbContext.OperatorTypesEntities.Select(t => t);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
