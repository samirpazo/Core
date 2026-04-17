using Sunexpert.Treasury.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;
using System;

namespace Sunexpert.Treasury.Repository
{

    public partial class TreasuryRepository : RepositoryDev, ITreasuryRepository
    {
        #region Variables
        protected TreasuryContext _DbContext;
        #endregion


        #region Constructor
        public TreasuryRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (TreasuryContext)context;
        }


        public DataTableAdapter PrfSampleQuantity_P(DataTableRequest dt)
        {
            throw new NotImplementedException();
        }


        #endregion

    }
}