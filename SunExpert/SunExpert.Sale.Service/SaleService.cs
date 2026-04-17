using SunExpert.Sale.Repository;
using SunExpert.Sale.RepositoryInterface.UoW;
using SunExpert.Sale.ServiceInterface;

namespace SunExpert.Sale.Service
{
    public partial class SaleService : ISaleService
    {
        public ISaleUoW GetUoWInstance()
        {
            return new SaleUow();
        }
    }
}
