using System;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.Security.RepositoryInterface;
namespace SunExpert.Security.Repository
{
    public sealed class SecurityUoW : UoWDev, ISecurityUoW, IDisposable
    {
        private ISecurityRepository _SecurityRepository;
        public SecurityUoW()
        {
            InternalContext = SecurityContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _SecurityRepository = SecurityRepositoryFactory.SecurityRepository(InternalContext);
        }
        public ISecurityRepository SecurityRepository
        {
            get
            {
                return _SecurityRepository;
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
                _SecurityRepository.Dispose();
                _SecurityRepository = null;

            }
            base.Dispose();
        }
        #endregion

    }
}
