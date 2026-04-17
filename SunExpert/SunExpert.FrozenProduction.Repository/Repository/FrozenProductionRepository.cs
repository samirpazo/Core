using System;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.FrozenProduction.RepositoryInterface.Repository;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository : RepositoryDev, IFrozenProductionRepository
    {
        #region Variables
        protected FrozenProductionContext _DbContext;
        #endregion

        #region Constructor
        public FrozenProductionRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (FrozenProductionContext)context;
        }

        public DataTableAdapter PrfSampleQuantity_P(DataTableRequest dt)
        {
            throw new NotImplementedException();
        }
        #endregion



    }
}
