using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.QueryManager.RepositoryInterface.Repository;

namespace SunExpert.QueryManager.Repository
{
    public partial class QueryManagerRepository : RepositoryDev, IQueryManagerRepository
    {

        #region Variables
        protected QueryManagerContext _DbContext;
        #endregion

        #region Constructor
        public QueryManagerRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (QueryManagerContext)context;
        }

        #endregion

    }
}
