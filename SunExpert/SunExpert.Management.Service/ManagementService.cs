using SunExpert.Management.Repository;
using SunExpert.Management.ServiceInterface;

namespace SunExpert.Management.Service
{
    public partial class ManagementService : IManagementService
    {


        private IManagementUoW GetUoWInstance()
        {
            return new ManagementUoW();
        }
    }
}
