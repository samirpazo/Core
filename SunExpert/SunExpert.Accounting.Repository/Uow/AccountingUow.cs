using SunExpert.Accounting.Repository.UoW;
using SunExpert.Accounting.RepositoryInterface.Repository;
using SunExpert.Accounting.RepositoryInterface.UoW;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using System;

namespace SunExpert.Accounting.Repository
{
    public sealed class AccountingUow : UoWDev, IAccountingUoW, IDisposable
    {

        private IAccountingRepository _AccountingRepository;
        public AccountingUow()
        {
            InternalContext = AccountingContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _AccountingRepository = AccountingRepositoryFactory.AccountingRepository(InternalContext);
        }
        public IAccountingRepository AccountingRepository
        {
            get
            {
                return _AccountingRepository;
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
                _AccountingRepository = null;

            }
            base.Dispose();
        }
        #endregion
    }
}
