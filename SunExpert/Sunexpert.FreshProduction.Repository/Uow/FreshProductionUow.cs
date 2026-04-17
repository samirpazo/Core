
using Sunexpert.FreshProduction.RepositoryInterface.Repository;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using System;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class FreshProductionUoW : UoWDev, IFreshProductionUoW, IDisposable
    {
        private IFreshProductionRepository _FreshProductionRepository;
        public FreshProductionUoW()
        {
            InternalContext = FreshProductionContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _FreshProductionRepository = FreshProductionRepositoryFactory.FreshProductionRepository(InternalContext);
        }
        public IFreshProductionRepository FreshProductionRepository
        {
            get
            {
                return _FreshProductionRepository;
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
                _FreshProductionRepository.Dispose();
                _FreshProductionRepository = null;

            }
            base.Dispose();
        }
        #endregion

    }
}
