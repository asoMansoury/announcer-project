using RuleBuilderInfra.Application.PresentationModels;
using RuleBuilderInfra.Domain.Entities;

namespace RuleBuilderInfra.Application.Services.Contracts
{
    public interface IActionService
    {
        Task InsertScannedActions();
        Task<List<BusinessServiceModel>> GetActions();
        Task<ActionEntity> AddActionAsync(RuleEntity ruleEntity);
        void UpdateActions();

        Task UpdateActions(RuleEntity prevEntity, RuleEntity updatedEntity);
       

    }
}
