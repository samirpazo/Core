using System;
using SunExpert.ExternalTrade.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository : RepositoryDev, IExternalTradeRepository
    {
        #region Variables
        protected ExternalTradeContext _DbContext;
        #endregion
        #region Constructor
        public ExternalTradeRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (ExternalTradeContext)context;
        }
        public DataTableAdapter PrfSampleQuantity_P(DataTableRequest dt)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
