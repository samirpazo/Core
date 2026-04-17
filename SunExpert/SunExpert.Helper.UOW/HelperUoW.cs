using System;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.Helper.Repository;

namespace SunExpert.Helper.UoW
{
    public sealed class HelperUoW : UoWDev, IDisposable
    {
        private HelperRepository _HelperRepository;
        public HelperUoW()
        {

            InternalContext = HelperContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _HelperRepository = HelperRepositoryFactory.HelperRepository(InternalContext);
        }
        public HelperRepository HelperRepository
        {
            get
            {
                return _HelperRepository;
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
                _HelperRepository = null;

            }
            base.Dispose();
        }
        #endregion

    }

}

