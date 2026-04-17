using System;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.FrozenProduction.RepositoryInterface.Repository;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrozenProductionUow : UoWDev, IFrozenProductionUoW, IDisposable
    {
        private IFrozenProductionRepository _FrozenProductionRepository;
        public FrozenProductionUow()
        {
            InternalContext = FrozenProductionContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _FrozenProductionRepository = FrozenProductionRepositoryFactory.FrozenProductionRepository(InternalContext);
        }
        public IFrozenProductionRepository FrozenProductionRepository
        {
            get
            {
                return _FrozenProductionRepository;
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
                _FrozenProductionRepository.Dispose();
                _FrozenProductionRepository = null;

            }
            base.Dispose();
        }
        #endregion
    }
}
