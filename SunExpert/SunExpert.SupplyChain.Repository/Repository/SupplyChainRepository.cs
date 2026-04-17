using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.SupplyChain.RepositoryInterface.Repository;

namespace SunExpert.SupplyChain.Repository
{

    public partial class SupplyChainRepository : RepositoryDev, ISupplyChainRepository
    {
        #region Variables
        protected SupplyChainContext _DbContext;
        #endregion


        #region Constructor
        public SupplyChainRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (SupplyChainContext)context;
        }
        #endregion
    }
}
