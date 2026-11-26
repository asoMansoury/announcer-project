using RuleBuilderInfra.Application.PresentationModels.BuisinessEngineModels;
using RuleBuilderInfra.Application.PresentationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RuleBuilderInfra.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace RuleBuilderInfra.Application.Services
{
    public interface ICallingBusinessServiceMediator<TContext> where TContext: DbContext
    {
        void InvokeAsync(string categoryService, string serviceName, string outputSearchJson, string inputParamsJson, IServiceProvider serviceProvider, params object[] objects);
        Task<object> InvokeAsync(Int64 ruleEntityId,IServiceProvider serviceProvider,CancellationToken cancellationToken, params object[] objects);
        Task<object> InvokeAsync(Int64 ruleEntityId, IServiceProvider serviceProvider,params object[] objects);
        Task<object> InvokeAsync(Int64 ruleEntityId, object outputSearchJson, IServiceProvider serviceProvider, params object[] objects);
        Task<object> InvokeAsync(RuleEntity ruleEntity, IServiceProvider serviceProvider, CancellationToken cancellationToken, params object[] objects);
        Task<object> InvokeAsync(RuleEntity ruleEntity, object outputSearchJson, IServiceProvider serviceProvider, CancellationToken cancellationToken, params object[] objects);
        Task<object> InvokeAsync(RuleEntity ruleEntity, IServiceProvider serviceProvider, params object[] objects);
    }
}

