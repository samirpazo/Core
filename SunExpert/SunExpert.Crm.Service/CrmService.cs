using SunExpert.Crm.Repository;
using SunExpert.Crm.RepositoryInterface.UoW;
using SunExpert.Crm.ServiceInterface;

namespace SunExpert.Crm.Service
{
    public partial class CrmService : ICrmService
    {
        private ICrmUoW GetUoWInstance()
        {
            return new CrmUow();
        }
    }
}
