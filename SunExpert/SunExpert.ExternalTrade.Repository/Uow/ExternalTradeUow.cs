using SunExpert.ExternalTrade.RepositoryInterface.Repository;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using System;

namespace SunExpert.ExternalTrade.Repository
{
    public sealed class ExternalTradeUow : UoWDev, IExternalTradeUoW, IDisposable
    {
        private IExternalTradeRepository _ExternalTradeRepository;
        public ExternalTradeUow()
        {
            InternalContext = ExternalTradeContextFactory.GetContext(SunExpertConnection.GetConnectionApp());
            _ExternalTradeRepository = ExternalTradeRepositoryFactory.ExternalTradeRepository(InternalContext);
        }
        public IExternalTradeRepository ExternalTradeRepository
        {
            get
            {
                return _ExternalTradeRepository;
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
                _ExternalTradeRepository = null;
            }
            base.Dispose();
        }
    }
}
