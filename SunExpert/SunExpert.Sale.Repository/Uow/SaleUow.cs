using System;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.Sale.RepositoryInterface.Repository;
using SunExpert.Sale.Repository.Context;
using SunExpert.Sale.RepositoryInterface.UoW;

namespace SunExpert.Sale.Repository
{
    public sealed class SaleUow : UoWDev, ISaleUoW, IDisposable
    {
        private ISaleRepository _SaleRepository;
        public SaleUow()
        {
            InternalContext = SaleContextFactory.GetContext(SunExpertConnection.GetConnectionApp());
            _SaleRepository = SaleRepositoryFactory.SaleRepository(InternalContext);
        }
        public ISaleRepository SaleRepository
        {
            get
            {
                return _SaleRepository;
            }
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                _SaleRepository.Dispose();
                _SaleRepository = null;
            }
            base.Dispose();
        }
    }
}
