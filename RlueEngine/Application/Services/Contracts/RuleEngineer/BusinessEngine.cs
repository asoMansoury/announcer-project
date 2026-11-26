using RuleBuilderInfra.Application.PresentationModels.BuisinessEngineModels;
using RuleBuilderInfra.Domain.Entities;

namespace RuleBuilderInfra.Application.Services.Contracts.RuleEngineer
{
    public abstract class BusinessEngine<TInuptBusiness>
        where TInuptBusiness : BusinessEngineModel
    {
        protected IServiceProvider _serviceProvider { get; set; }
        protected TInuptBusiness _inputValue;
        public BusinessEngine(IServiceProvider serviceProvider)
        {
            this._serviceProvider = serviceProvider;
        }



        public Task<object> InvokeAsync(string outputSearchJson, BusinessEngineModel inputValue, params object[] objects)
        {
            _inputValue = (TInuptBusiness)inputValue;
            // Call the protected abstract method that derived classes must implement
            return PerformAsyncLogic(outputSearchJson, _inputValue, objects);
        }

        protected abstract Task<object> PerformAsyncLogic(string outputSearchJson, TInuptBusiness inuptBusiness, params object[] objects);
    }


}
