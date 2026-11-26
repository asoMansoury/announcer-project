using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Application.PresentationModels.BuisinessEngineModels
{
    public class Tax2Model : BusinessEngineModel
    {
        public int taxAmout { get; set; }
    }
    public class TaxCalculatorForFakeModel : BusinessEngineModel
    {
        public int tax { get; set; }
    }

    public class TaxCalculatorForFakeModelResponse
    {
        public decimal CineplexTax { get; set; }
        public decimal DistributerTax { get; set; }
    }

    public class TaxCalculatorClient : BusinessEngineModel
    {
        public int EarnedAmount { get; set; }
    }

    public class Taxtest : BusinessEngineModel
    {
        public string name { get; set; }
        public string description { get; set; }

        public DateTime sessionDate { get; set; }

        public int Age { get; set; }

        public Guid id { get; set; }

    }
}
