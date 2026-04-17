using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SunExpert.Framework.Enum;

namespace SunExpert.Framework.DataUoWInterface
{
    public interface IUoWDev : IDisposable
    {
        #region Methods
        void Add<T>(T entity) where T : class;
        void Add<T>(IEnumerable<T> entities) where T : class;
        void Attach<T>(T entity) where T : class;
        void Attach<T>(IEnumerable<T> entities) where T : class;
        void BeginTransaction();
        void ChangeState<T>(T entity, EFEntityState state);
        void ChangeState<T>(ICollection<T> entities, EFEntityState state);
        void Commit();
        void Reload<T>(T entity);
        void Rollback();
        int SaveChanges();
        void SaveChangesTransaction();
        Task<int> SaveChangesTransactionAsync();
        IQueryable<T> Query<T>() where T : class; // Agregar esta línea

        #endregion
    }
}
