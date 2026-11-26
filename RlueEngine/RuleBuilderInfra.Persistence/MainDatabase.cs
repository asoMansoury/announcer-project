using Microsoft.EntityFrameworkCore;
using RuleBuilderInfra.Domain.Entities;

namespace RuleBuilderInfra.Persistence
{
    public class MainDatabase : DbContext
    {
        public MainDatabase(DbContextOptions<MainDatabase> options) : base(options) { }

        public DbSet<FakeDataEntity> fakeDataEntities { get; set; }
        public DbSet<ProvincesEntity> provincesEntities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new FakeDataEntityConfiguration());
            var fakeDataEntities = CommonUtility.LoadJsonFile<List<FakeDataEntity>>("FakeData.json");
            var provinceEntities = CommonUtility.LoadJsonFile<List<ProvincesEntity>>("Provinces.json");

            fakeDataEntities?.ForEach(fakeDataEntity =>
            {
                modelBuilder.Entity<FakeDataEntity>().HasData(fakeDataEntity);
            });
            provinceEntities?.ForEach(provinceEntity =>
            {
                modelBuilder.Entity<ProvincesEntity>().HasData(provinceEntity);
            });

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
