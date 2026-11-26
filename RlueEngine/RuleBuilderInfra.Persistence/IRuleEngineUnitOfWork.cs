using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RuleBuilderInfra.Persistence
{
    public interface IRuleEngineUnitOfWork
    {
        bool CommitToDatabase();
        Task CommitToDatabaseAsync();
        List<EntityEntry> GetAllAddedEntities();
        List<EntityEntry> GetAllUpdatedEntities();

        void Clear();

    }

    public class UnitOfWork : IRuleEngineUnitOfWork
    {
        private readonly RuleEngineContext _dbContext;
        public UnitOfWork(RuleEngineContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public void Clear()
        {
            this._dbContext.ChangeTracker.Clear();
        }

        public bool CommitToDatabase()
        {
            try
            {



                _dbContext.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task CommitToDatabaseAsync()
        {
            try
            {
                _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<EntityEntry> GetAllAddedEntities()
        {
            return _dbContext.ChangeTracker
                        .Entries()
                        .Where(e => e.State == EntityState.Added).ToList();


        }

        public List<EntityEntry> GetAllUpdatedEntities()
        {
            return _dbContext.ChangeTracker
                                .Entries()
                                .Where(e => e.State == EntityState.Modified).ToList();
        }
    }
}
