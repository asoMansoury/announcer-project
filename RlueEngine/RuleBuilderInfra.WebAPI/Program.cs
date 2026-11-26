using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RuleBuilderInfra.Persistence;
using RuleBuilderInfra.Application;
using Microsoft.Extensions.DependencyInjection;
using RuleBuilderInfra.Application.Services.Contracts;
using RuleBuilderInfra.Application.Services.Implementations;
using RuleBuilderInfra.Persistence.Repositories.Contracts;
using RuleBuilderInfra.Persistence.Repositories.Implementations;
using RuleBuilderInfra.Application.Services;
using ApplicationTest.Services;

var builder = WebApplication.CreateBuilder(args);
ConfigurationManager? Configuration = builder.Configuration;
String connectionStringMain = Configuration.GetConnectionString("DefaultConnectionMain");
String connectionString = Configuration.GetConnectionString("DefaultConnection");
// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddDbContext<MainDatabase>((options) =>
{
    options.UseSqlServer(connectionStringMain);
});

builder.Services.DependencyInjectionEntityFramework<MainDatabase>((options) =>
{
    options.UseSqlServer(connectionStringMain,
        sqlServerOptions => sqlServerOptions.EnableRetryOnFailure(
            maxRetryCount: 1, // Number of retry attempts
            maxRetryDelay: TimeSpan.FromSeconds(5), // Maximum delay between retries
            errorNumbersToAdd: null // List of additional SQL error numbers that should trigger a retry
        ));
});

builder.Services.AddTransient<IFakeDataRepository, FakeDataRepository>();

builder.Services.AddTransient<IFakeDataService, FakeDataService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();
// Configure the HTTP request pipeline.

using (var scope = app.Services.CreateScope())
{
    var categoryManagerService = scope.ServiceProvider.GetService<ICategoryManagerService>();
    categoryManagerService.RegisterNewCategoryService(typeof(BusinessApplicationTest).Assembly, "EIS_2.0_CELP_STAR");

}

using (var scope = app.Services.CreateScope())
{
    var actionService = scope.ServiceProvider.GetService<IActionService>();
    await actionService.InsertScannedActions();
}


app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
