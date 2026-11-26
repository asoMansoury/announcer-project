using RuleBuilderInfra.Domain.Entities;

namespace RuleBuilderInfra.Persistence.Repositories.Contracts
{
    public interface IActionEntityRepository
    {
        Task<ActionEntity> AddAsync(ActionEntity entity);
        Task<List<ActionEntity>> GetAllAsync();
        bool HasAny();

        Task<List<ActionEntity>> EntitiesWhichNotAdded(List<ActionEntity> entities);

        Task<List<ActionEntity>> Where(Func<ActionEntity, bool> predicate);
        List<ActionEntity> GetActiveActions();
        Task<ActionEntity> GetActionEntityByName(string actionName,string categoryService);
        Task<ActionEntity> GetActionEntityById(Int64 id);

        Task<List<ActionEntity>> GetAllActionEntitiesByIds(List<Int64> ids);
    }
}
