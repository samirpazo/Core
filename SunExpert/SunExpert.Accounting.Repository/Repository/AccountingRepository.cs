using SunExpert.Accounting.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;

namespace SunExpert.Accounting.Repository
{
    public partial class AccountingRepository : RepositoryDev, IAccountingRepository
    {
        #region Variables
        protected AccountingContext _DbContext;
        #endregion


        #region Constructor
        public AccountingRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (AccountingContext)context;
        }
        #endregion
    }
}
