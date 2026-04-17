using System;
using Sunexpert.FreshProduction.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{

    public partial class FreshProductionRepository : RepositoryDev, IFreshProductionRepository
    {
        #region Variables
        protected FreshProductionContext _DbContext;
        #endregion


        #region Constructor
        public FreshProductionRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (FreshProductionContext)context;
        }


        public DataTableAdapter PrfSampleQuantity_P(DataTableRequest dt)
        {
            throw new NotImplementedException();
        }

        #endregion

    }
}