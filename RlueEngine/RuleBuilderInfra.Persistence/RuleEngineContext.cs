using Microsoft.EntityFrameworkCore;
using RuleBuilderInfra.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Persistence
{
    public class RuleEngineContext : DbContext
    {
        private readonly string _schema ;
        public RuleEngineContext(DbContextOptions<RuleEngineContext> options,string schema ="dbo") : base(options) { 
            _schema = schema;
        }
        
        public DbSet<ConditionEntity> ConditionEntities { get; set; }
        public DbSet<FieldOperatorJoiningEntity> FieldOperatorJoiningEntities { get; set; }
        public DbSet<FieldTypesEntity> FieldTypesEntities { get; set; }
        public DbSet<OperatorTypesEntity> OperatorTypesEntities { get; set; }

        public DbSet<ConditionRuleEntity> ConditionRuleEntities { get; set; }
        public DbSet<RuleEntity> RuleEntities { get; set; }
        public DbSet<ActionEntity> ActionEntities { get; set; }
        public DbSet<ActionPropertiesEntity> ActionPropertisEntities { get; set; }
        public DbSet<ActionRulePropertiesEntity> ActionRulePropertiesEntities { get; set; }
        public DbSet<ActionRuleEntity> ActionRuleEntities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ConditionEntityConfiguration());
            modelBuilder.ApplyConfiguration(new FieldOperatorJoiningEntityConfiguration());
            modelBuilder.ApplyConfiguration(new FieldTypesEntityConfiguration());
            modelBuilder.ApplyConfiguration(new OperatorTypesEntityConfiguration());
            modelBuilder.ApplyConfiguration(new RuleEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ConditionRuleEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ActionEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ActionPropertiesEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ActionRuleEntityConfiguration());
            modelBuilder.ApplyConfiguration(new ActionRulePropertiesEntityConfiguration());
            modelBuilder.HasDefaultSchema(_schema);
            modelBuilder.SeedingDatabase();
            base.OnModelCreating(modelBuilder);


        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
    }
}
