using Azure.Core;
using Newtonsoft.Json;
using RuleBuilderInfra.Application.PresentationModels;
using RuleBuilderInfra.Application.PresentationModels.BuisinessEngineModels;
using RuleBuilderInfra.Application.Services.Contracts;
using RuleBuilderInfra.Application.Services.Contracts.RuleEngineer;
using RuleBuilderInfra.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RuleBuilderInfra.Application.Services.Implementations.RuleEngineer
{
    public class TaxCalcsecondS : BusinessEngine<Tax2Model>
    {
        public TaxCalcsecondS(IServiceProvider serviceProvider) : base(serviceProvider)
        {
        }

        protected override Task<object> PerformAsyncLogic(string outputSearchJson, Tax2Model inuptBusiness, params object[] objects)
        {
            throw new NotImplementedException();
        }
    }
    public class TaxCalculatorForFakeService : BusinessEngine<TaxCalculatorForFakeModel>
    {
        public TaxCalculatorForFakeService(IServiceProvider serviceProvider) : base(serviceProvider)
        {
        }

        protected override Task<object> PerformAsyncLogic(string outputSearchJson, TaxCalculatorForFakeModel inuptBusiness, params object[] objects)
        {
            var outbputDesrilizedOnb = JsonConvert.DeserializeObject<List<FakeDataEntity>>(outputSearchJson);
            var uiParams = objects[0] as TaxCalculatorClient;
            //var uiParams = JsonConvert.DeserializeObject<TaxCalculatorClient>(objects[0].ToString())
            TaxlCalcModelResponse response = new TaxlCalcModelResponse();
            decimal taxPercent = (decimal)inuptBusiness.tax / 100;

            var distributerTax = uiParams.EarnedAmount * taxPercent;
            var cineplexTax = uiParams.EarnedAmount - distributerTax;
            var anynoymosResult = new TaxCalculatorForFakeModelResponse {CineplexTax =  cineplexTax,DistributerTax= distributerTax };
            return Task.FromResult<object>(anynoymosResult);
        }
    }

    public class TaxTest : BusinessEngine<Taxtest>
    {
        public TaxTest(IServiceProvider serviceProvider) : base(serviceProvider)
        {
        }

        protected override Task<object> PerformAsyncLogic(string outputSearchJson, Taxtest inuptBusiness, params object[] objects)
        {
            var desrilizedObject = JsonConvert.DeserializeObject<List<FakeDataEntity>>(outputSearchJson);
            foreach (var item in desrilizedObject)
            {
                item.Distributor = inuptBusiness.name;
            }
            throw new NotImplementedException();
        }
    }
}
