using SunExpert.DinningHall.RepositoryInterface.Repository;
using SunExpert.DinningHall.RepositoryInterface.UoW;
using SunExpert.Framework.ConnectionSecurity;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataUoW;
using System;

namespace SunExpert.DinningHall.Repository
{
    public class DinningHallUoW : UoWDev, IDinningHallUoW, IDisposable
    {
        private IDinningHallRepository _DinningHallRepository;
        public DinningHallUoW()
        {
            InternalContext = (IContextDbContext)DinningHallContextFactory.GetContext(SunExpertConnection.GetConnectionApp());

            _DinningHallRepository = DinningHallRepositoryFactory.DinningHallRepository(InternalContext);
        }
        public IDinningHallRepository DinningHallRepository
        {
            get
            {
                return _DinningHallRepository;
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
                _DinningHallRepository = null;

            }
            base.Dispose();
        }
        #endregion

    }
}
