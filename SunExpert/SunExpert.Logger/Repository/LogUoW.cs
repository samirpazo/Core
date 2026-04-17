using System;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;

namespace SunExpert.Logger
{
    public sealed class LogUoW : UoWDev, ILogUoW, IDisposable
    {
        private ILogRepository _LogRepository;
        public LogUoW()
        {
            InternalContext = LogContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _LogRepository = LogRepositoryFactory.LogRepository(InternalContext);
        }
        public ILogRepository LogRepository
        {
            get
            {
                return _LogRepository;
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
                _LogRepository.Dispose();
                _LogRepository = null;

            }
            base.Dispose();
        }
        #endregion
    }
}
