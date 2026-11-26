using Microsoft.Extensions.DependencyInjection;
using RuleBuilderInfra.Application.Services.Contracts.RuleEngineer;
using RuleBuilderInfra.Application.Services.Contracts;
using RuleBuilderInfra.Application.Services.Implementations.RuleEngineer;
using RuleBuilderInfra.Application.Services.Implementations;
using RuleBuilderInfra.Application.Services;
using RuleBuilderInfra.Persistence.Repositories.Contracts.RuleEngine;
using RuleBuilderInfra.Persistence.Repositories.Contracts;
using RuleBuilderInfra.Persistence.Repositories.Implementations.RuleEngine;
using RuleBuilderInfra.Persistence.Repositories.Implementations;
using RuleBuilderInfra.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Update.Internal;
using Microsoft.AspNetCore.Builder;
using RuleBuilderInfra.Persistence.Migrations;


namespace RuleBuilderInfra.Application
{
    public static class ContainerConfiguration
    {
        public static async void DependencyInjectionEntityFramework<YourContext>(this IServiceCollection serviceDescriptors, Action<DbContextOptionsBuilder> dbContextOptions,string schemaName="dbo") where YourContext : DbContext
        {

            var ruleEngineOptionsBuilder = new DbContextOptionsBuilder<RuleEngineContext>();
            serviceDescriptors.AddDbContext<RuleEngineContext>(dbContextOptions);
            serviceDescriptors.AddScoped<IScanEntitiesEngineService<YourContext>, ScanEntitiesEngineService<YourContext>>();
            serviceDescriptors.AddScoped<ICallingBusinessServiceMediator<YourContext>, BusinessServiceDescriptors<YourContext>>();

            #region Repositories
            serviceDescriptors.AddScoped<IRuleEngineUnitOfWork, UnitOfWork>();
            serviceDescriptors.AddScoped<IConditionRepository, ConditionRepository>();
            serviceDescriptors.AddScoped<IFieldOperatorJoiningRepository, FieldOperatorJoiningRepository>();
            serviceDescriptors.AddScoped<IOperatorTypesRepository, OperatorTypesRepository>();
            serviceDescriptors.AddScoped<IFieldTypesRepository, FieldTypesRepository>();
            serviceDescriptors.AddScoped(typeof(IRuleBuilderEngineRepo<>), typeof(RuleBuilderEngineRepo<>));
            serviceDescriptors.AddScoped(typeof(ICheckEntityIsScanned<>), typeof(CheckEntityIsScanned<>));

            serviceDescriptors.AddScoped(typeof(IQueryBuilderRepositoryExternal<,>), typeof(QueryBuilderRepositoryExternal<,>));
            serviceDescriptors.AddSingleton<ICategoryManagerService, CategoryManagerService>();
            serviceDescriptors.AddScoped<IRuleEntityRepository, RuleEntityRepository>();
            serviceDescriptors.AddScoped<IConditionRuleEntityRepository, ConditionRuleEntityRepository>();
            serviceDescriptors.AddScoped<IActionEntityRepository, ActionEntityRepository>();
            serviceDescriptors.AddScoped<IActionPropertiesEntityRepository, ActionPropertiesEntityRepository>();

            serviceDescriptors.AddScoped<IActionRuleEntityRepository, ActionRuleEntityRepository>();
            serviceDescriptors.AddScoped<IActionRulePropertiesEntityRepository, ActionRulePropertiesEntityRepository>();

            serviceDescriptors.AddScoped<IActionService, ActionService>();
            serviceDescriptors.AddScoped<IRuleManagerService, RuleManagerService>();
            #endregion

            #region Services
            serviceDescriptors.AddScoped<IConditionService, ConditionService>();
            serviceDescriptors.AddScoped<IFieldOperatorJoiningService, FieldOperatorJoiningService>();
            serviceDescriptors.AddScoped<IFieldTypesService, FieldTypesService>();
            serviceDescriptors.AddScoped<IOperatorTypesService, OperatorTypesService>();
            #endregion

            using (var scope = serviceDescriptors.BuildServiceProvider().CreateScope())
            {
                //var actionService = scope.ServiceProvider.GetService<IActionService>();
                //await actionService.InsertScannedActions();
                var dbContext = scope.ServiceProvider.GetRequiredService<RuleEngineContext>();
                var migrationsAssembly = typeof(firstMigration).Assembly;
                dbContext.Database.Migrate();
                dbContext.SaveChanges();
            }

        }

        public static void DependencyInjectionSqlLiteDB(this IServiceCollection serviceDescriptors, string ConnectionString)
        {

        }

        public static IApplicationBuilder UseRuleBuilder(this IApplicationBuilder app)
        {
            ArgumentNullException.ThrowIfNull(app);

            //using (var scope = app.Services.CreateScope())
            //{

            //    var actionService = scope.ServiceProvider.GetService<IActionService>();
            //    await actionService.InsertScannedActions();
            //}

            return app;
        }

    }
}
