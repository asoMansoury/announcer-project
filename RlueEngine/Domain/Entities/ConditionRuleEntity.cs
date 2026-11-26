using System.Text.Json.Serialization;

namespace RuleBuilderInfra.Domain.Entities
{
    public class ConditionRuleEntity
    {
        public int Id { get; set; }
        public String PropertyName { get; set; }


        public String Value { get; set; }
        public bool IsActive { get; set; }



        public int? ParentId { get; set; }
        public ConditionRuleEntity? Parent { get; set; }
        public List<ConditionRuleEntity>? Conditions { get; set; }

        public Int64? RuleEntityId { get;set; }
        public RuleEntity? RuleEntity { get; set; }

        public String? OperatorTypeCode { get; set; }

        public OperatorTypesEntity? OperatorTypesEntity { get; set; }

        [JsonIgnore]
        public String? ConditionCode { get; set; }
        [JsonIgnore]
        public int? ConditionEntityId { get; set; }
        [JsonIgnore]
        public ConditionEntity? ConditionEntity { get; set; }
    }
}
