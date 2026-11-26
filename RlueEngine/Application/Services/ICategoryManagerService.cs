using System.Reflection;
using RuleBuilderInfra.Application.PresentationModels;

namespace RuleBuilderInfra.Application.Services
{
    public interface ICategoryManagerService
    {
        object GetSelectedServiceType(IServiceProvider serviceProvider, string categoryService, string serviceName);
        Type GetInuptBusiness(IServiceProvider serviceProvider,string categoryService, string serviceName);
        List<BusinessServiceModel> GetBusinessServices(IServiceProvider serviceProvider);

        List<BuisinessServicePropertis> GetServiceInputProperties(IServiceProvider serviceProvider, string CategoryService, string ServiceName, CancellationToken cancellationToken);
        List<CategoryServiceModel> GetAllCategories();

        void RegisterNewCategoryService(Assembly categoryService, string categoryName);

        void RegisterNewBusinesServices(Assembly businessAssembly, string serviceName, string categoryName);
    }
}
