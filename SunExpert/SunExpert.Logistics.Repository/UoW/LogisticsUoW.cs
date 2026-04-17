using System;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataUoW;
using SunExpert.Logistics.Repository.Context;
using SunExpert.Logistics.Repository.Repository;
using SunExpert.Logistics.RepositoryInterface.Repository;
using SunExpert.Logistics.RepositoryInterface.UoW;

namespace SunExpert.Logistics.Repository.UoW
{
    public sealed class LogisticsUoW : UoWDev, ILogisticsUoW, IDisposable
    {
        private ILogisticsRepository _LogisticsRepository;
        public LogisticsUoW()
        {
            InternalContext = (IContextDbContext)LogisticsContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _LogisticsRepository = LogisticsRepositoryFactory.HumanResourceRepository(InternalContext);
        }
        public ILogisticsRepository LogisticsRepository
        {
            get
            {
                return _LogisticsRepository;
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
                _LogisticsRepository = null;

            }
            base.Dispose();
        }
        #endregion

    }

}
