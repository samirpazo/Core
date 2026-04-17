using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.SupplyChain.RepositoryInterface.Repository;
using SunExpert.SupplyChain.RepositoryInterface.UoW;
using System;

namespace SunExpert.SupplyChain.Repository
{
    public sealed class SupplyChainUoW : UoWDev, ISupplyChainUoW, IDisposable
    {
        private ISupplyChainRepository _SupplyChainRepository;
        public SupplyChainUoW()
        {
            InternalContext = SupplyChainContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _SupplyChainRepository = SupplyChainRepositoryFactory.SupplyChainRepository(InternalContext);
        }

        public ISupplyChainRepository SupplyChainRepository
        {
            get
            {
                return _SupplyChainRepository;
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
                _SupplyChainRepository.Dispose();
                _SupplyChainRepository = null;

            }
            base.Dispose();
        }
        #endregion
    }
}
