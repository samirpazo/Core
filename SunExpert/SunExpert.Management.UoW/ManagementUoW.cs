using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.Management.Repository;
using SunExpert.Management.RepositoryInterface;
using System;

namespace SunExpert.Management.UoW
{
    public sealed class ManagementUoW : UoWDev,  IDisposable
    {
        private IManagementRepository _ManagementRepository;
        public ManagementUoW()
        {
            InternalContext = ManagementRepositoryFactory.ManagementContext(SunExpertConnection.GetConnectionApp());
            
            _ManagementRepository = ManagementRepositoryFactory.ManagementRepository(InternalContext);
        }
        public IManagementRepository ManagementRepository
        {
            get
            {
                return _ManagementRepository;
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
                _ManagementRepository = null;
            }
            base.Dispose();
        }
        #endregion
    }
}
