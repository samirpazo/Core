using SunExpert.Accounting.Repository;
using SunExpert.Accounting.RepositoryInterface.UoW;
using SunExpert.Accounting.ServiceInterface;

namespace SunExpert.Accounting.Service
{
    public partial class AccountingService : IAccountingService
    {
        private IAccountingUoW GetUoWInstance()
        {
            return new AccountingUow();
        }
    }
}
