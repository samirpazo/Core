using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.Utility.RepositoryInterface.Repository;
using SunExpert.Utility.RepositoryInterface.UoW;
using System;

namespace SunExpert.Utility.Repository
{
    public sealed class UtilityUow : UoWDev, IUtilityUoW, IDisposable
    {
        private IUtilityRepository _UtilityRepository;
        public UtilityUow()
        {
            InternalContext = UtilityContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _UtilityRepository = UtilityRepositoryFactory.UtilityRepository(InternalContext);
        }
        public IUtilityRepository UtilityRepository
        {
            get
            {
                return _UtilityRepository;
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
                _UtilityRepository.Dispose();
                _UtilityRepository = null;

            }
            base.Dispose();
        }
        #endregion
    }
}
