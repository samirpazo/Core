using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataUoW;
using SunExpert.General.Repository;
using SunExpert.HumanResource.RepositoryInterface.Repository;
using SunExpert.HumanResource.RepositoryInterface;
using System;

namespace SunExpert.HumanResource.Repository
{
    public sealed class HumanResourceUoW : UoWDev, IHumanResourceUoW, IDisposable
    {
        private IHumanResourceRepository _HumanResourceRepository;
        public HumanResourceUoW()
        {
            InternalContext = (IContextDbContext)HumanResourceContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _HumanResourceRepository = HumanResourceRepositoryFactory.HumanResourceRepository(InternalContext);
        }
        public IHumanResourceRepository HumanResourceRepository
        {
            get
            {
                return _HumanResourceRepository;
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
                _HumanResourceRepository = null;

            }
            base.Dispose();
        }
        #endregion

    }

}

