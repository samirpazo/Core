using System;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataUoW;
using SunExpert.InformationTechnology.RepositoryInterface.Repository;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;

namespace SunExpert.InformationTechnology.Repository
{
    public sealed class InformationTechnologyUow : UoWDev, IInformationTechnologyUoW, IDisposable
    {
        private IInformationTechnologyRepository _InformationTechnologyRepository;
        public InformationTechnologyUow()
        {
            InternalContext = InformationTechnologyContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _InformationTechnologyRepository = InformationTechnologyRepositoryFactory.InformationTechnologyRepository(InternalContext);
        }
        public IInformationTechnologyRepository InformationTechnologyRepository
        {
            get
            {
                return _InformationTechnologyRepository;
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
                _InformationTechnologyRepository.Dispose();
                _InformationTechnologyRepository = null;

            }
            base.Dispose();
        }
        #endregion
    }
}
