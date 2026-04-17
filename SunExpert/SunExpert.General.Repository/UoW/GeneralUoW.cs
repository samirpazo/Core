using System;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.General.RepositoryInterface;
namespace SunExpert.General.Repository
{
    public sealed class GeneralUoW : UoWDev, IGeneralUoW, IDisposable
    {
        private IGeneralRepository _GeneralRepository;
        public GeneralUoW()
        {
            InternalContext = GeneralContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _GeneralRepository = GeneralRepositoryFactory.GeneralRepository(InternalContext);
        }
        public IGeneralRepository GeneralRepository
        {
            get
            {
                return _GeneralRepository;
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
                _GeneralRepository = null;
            }
            base.Dispose();
        }
        #endregion

    }
}
