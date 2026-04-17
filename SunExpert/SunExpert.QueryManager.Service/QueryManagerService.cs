using SunExpert.QueryManager.Repository;
using SunExpert.QueryManager.RepositoryInterface.UoW;
using SunExpert.QueryManager.ServiceInterface;

namespace SunExpert.QueryManager.Service
{
    public partial class QueryManagerService : IQueryManagerService
    {
        private IQueryManagerUoW GetUoWInstance()
        {
            return new QueryManagerUow();
            //return _securityUoW;
        }
    }
}
