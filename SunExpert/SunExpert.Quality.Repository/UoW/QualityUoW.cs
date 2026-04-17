using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataUoW;
using SunExpert.Quality.RepositoryInterface;
using System;

namespace SunExpert.Quality.Repository
{
    public sealed class QualityUoW : UoWDev, IQualityUoW, IDisposable
    {
        private IQualityRepository _QualityRepository;
        public QualityUoW()
        {
            InternalContext = QualityContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _QualityRepository = QualityRepositoryFactory.QualityRepository(InternalContext);
        }
        public IQualityRepository QualityRepository
        {
            get
            {
                return _QualityRepository;
            }
        }


        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                _QualityRepository.Dispose();
                _QualityRepository = null;
            }
            base.Dispose();
        }
    }
}
