using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;
using SunExpert.Utility.RepositoryInterface.Repository;
using System;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityRepository : RepositoryDev, IUtilityRepository
    {
        #region Variables
        protected UtilityContext _DbContext;
        #endregion

        #region Constructor
        public UtilityRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (UtilityContext)context;
        }


        public DataTableAdapter PrfSampleQuantity_P(DataTableRequest dt)
        {
            throw new NotImplementedException();
        }


        #endregion
    }
}
