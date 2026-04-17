using System;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Repository
{
    public sealed class TechnicalAssistanceUow : UoWDev, ITechnicalAssistanceUoW, IDisposable
    {
        private ITechnicalAssistanceRepository _TechnicalAssistanceRepository;
        public TechnicalAssistanceUow()
        {
            InternalContext = TechnicalAssistanceContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _TechnicalAssistanceRepository = TechnicalAssistanceRepositoryFactory.TechnicalAssistanceRepository(InternalContext);
        }
        public ITechnicalAssistanceRepository TechnicalAssistanceRepository
        {
            get
            {
                return _TechnicalAssistanceRepository;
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
                _TechnicalAssistanceRepository.Dispose();
                _TechnicalAssistanceRepository = null;

            }
            base.Dispose();
        }
        #endregion

    }
}
