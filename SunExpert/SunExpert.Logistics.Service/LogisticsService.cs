using SunExpert.Logistics.Repository.UoW;
using SunExpert.Logistics.RepositoryInterface.UoW;
using SunExpert.Logistics.ServiceInterface;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService : ILogisticsService
    {
        private ILogisticsUoW GetUoWInstance()
        {
            return new LogisticsUoW();
        }


    }
}
