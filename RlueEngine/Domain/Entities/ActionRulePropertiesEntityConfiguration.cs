using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace RuleBuilderInfra.Domain.Entities
{
    public class ActionRulePropertiesEntityConfiguration : IEntityTypeConfiguration<ActionRulePropertiesEntity>
    {
        public void Configure(EntityTypeBuilder<ActionRulePropertiesEntity> builder)
        {
            builder.ToTable("RuleEng_ActionRuleProperties_Entity");

            builder.HasKey(e => new { e.Id });

            builder.HasOne((parent) => parent.ActionRuleEntity)
                .WithMany((parent) => parent.actionRulePropertiesEntities)
                .HasForeignKey(foreign => foreign.ActionRuleEntityId);

            builder.HasOne((parent) => parent.ActionPropertyEntity)
                .WithMany((parent) => parent.actionRulePropertiesEntities)
                .HasForeignKey(foreign => foreign.ActionPropertyEntityId);


        }
    }
}
