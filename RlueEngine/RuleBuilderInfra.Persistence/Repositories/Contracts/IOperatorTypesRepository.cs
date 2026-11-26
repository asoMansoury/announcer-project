using RuleBuilderInfra.Domain.Entities;

namespace RuleBuilderInfra.Persistence.Repositories.Contracts
{
    public interface IOperatorTypesRepository
    {
        Task<IQueryable<OperatorTypesEntity>> GetOperatorTypesAsync();
    }
}
