using Sunexpert.Treasury.Repository;
using Sunexpert.Treasury.RepositoryInterface.UoW;
using SunExpert.Treasury.ServiceInterface;

namespace SunExpert.Treasury.Service
{
    public partial class TreasuryService : ITreasuryService
    {
        private ITreasuryUoW GetUoWInstance()
        {
            return new TreasuryUow();
        }


    }
}

