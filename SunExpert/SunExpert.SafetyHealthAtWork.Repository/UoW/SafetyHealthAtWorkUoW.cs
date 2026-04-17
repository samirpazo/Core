using System;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.SafetyHealthAtWork.RepositoryInterface;
using SunExpert.SafetyHealthAtWork.RepositoryInterface.Uow;

namespace SunExpert.SafetyHealthAtWork.Repository
{
    public sealed class SafetyHealthAtWorkUoW : UoWDev, ISafetyHealthAtWorkUoW, IDisposable
    {
        private ISafetyHealthAtWorkRepository _SafetyHealthAtWorkRepository;
        public SafetyHealthAtWorkUoW()
        {
            InternalContext = SafetyHealtAtWorkRepositoryFactory.ManagementContext(SunExpertConnection.GetConnectionApp());

            _SafetyHealthAtWorkRepository = SafetyHealtAtWorkRepositoryFactory.SafetyHealtAtWorkRepository(InternalContext);
        }
        public ISafetyHealthAtWorkRepository SafetyHealthAtWorkRepository
        {
            get
            {
                return _SafetyHealthAtWorkRepository;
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
                _SafetyHealthAtWorkRepository = null;
            }
            base.Dispose();
        }
        #endregion
    }
}
