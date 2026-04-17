using Sunexpert.Treasury.RepositoryInterface.Repository;
using Sunexpert.Treasury.RepositoryInterface.UoW;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using System;

namespace Sunexpert.Treasury.Repository
{
    public sealed class TreasuryUow : UoWDev, ITreasuryUoW, IDisposable
    {
        private ITreasuryRepository _TreasuryRepository;
        public TreasuryUow()
        {
            InternalContext = TreasuryContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _TreasuryRepository = TreasuryRepositoryFactory.TreasuryRepository(InternalContext);
        }
        public ITreasuryRepository TreasuryRepository
        {
            get
            {
                return _TreasuryRepository;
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
                _TreasuryRepository.Dispose();
                _TreasuryRepository = null;

            }
            base.Dispose();
        }
        #endregion

    }
}
