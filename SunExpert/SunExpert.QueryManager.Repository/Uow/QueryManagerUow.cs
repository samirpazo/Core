using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.QueryManager.RepositoryInterface.Repository;
using SunExpert.QueryManager.RepositoryInterface.UoW;
using System;

namespace SunExpert.QueryManager.Repository
{
    public sealed class QueryManagerUow : UoWDev, IQueryManagerUoW, IDisposable
    {
        private IQueryManagerRepository _QueryManagerRepository;
        public QueryManagerUow()
        {
            InternalContext = QueryManagerContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _QueryManagerRepository = QueryManagerRepositoryFactory.QueryManagerRepository(InternalContext);
        }

        public IQueryManagerRepository QueryManagerRepository
        {
            get
            {
                return _QueryManagerRepository;
            }
        }


        #region IDisposable
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                _QueryManagerRepository.Dispose();
                _QueryManagerRepository = null;

            }
            base.Dispose();
        }
        #endregion
    }
}
