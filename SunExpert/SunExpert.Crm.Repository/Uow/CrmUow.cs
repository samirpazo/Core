using SunExpert.Crm.RepositoryInterface.Repository;
using SunExpert.Crm.RepositoryInterface.UoW;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using System;

namespace SunExpert.Crm.Repository
{
    public sealed class CrmUow : UoWDev, ICrmUoW, IDisposable
    {
        private ICrmRepository _CrmRepository;
        public CrmUow()
        {
            InternalContext = CrmContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _CrmRepository = CrmRepositoryFactory.CrmRepository(InternalContext);
        }
        public ICrmRepository CrmRepository
        {
            get
            {
                return _CrmRepository;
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
                _CrmRepository = null;

            }
            base.Dispose();
        }
        #endregion
    }
}
