using System;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.HelpDesk.Domain.IRepository;

namespace SunExpert.HelpDesk.Repository
{
    public sealed class HelpDeskUow : UoWDev, IHelpDeskUow, IDisposable
    {
        private IHelpDeskRepository _HelpDeskRepository;

        public HelpDeskUow()
        {
            InternalContext = HelpDeskContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _HelpDeskRepository = HelpDeskRepositoryFactory.HelpDeskRepository(InternalContext);

        }

        public IHelpDeskRepository HelpDeskRepository
        {
            get
            {
                return _HelpDeskRepository;
            }
        }

        #region IDisposible
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public void Dispose(bool disposing)
        {
            if (disposing)
            {
                _HelpDeskRepository.Dispose();
                _HelpDeskRepository = null;
            }
            base.Dispose();
        }
        #endregion
    }
}
