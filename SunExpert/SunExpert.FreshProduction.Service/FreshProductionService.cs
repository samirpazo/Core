using Sunexpert.FreshProduction.Repository;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService : IFreshProductionService
    {


        //public IRealTime real {get;set}
        //public FreshProductionService()
        //{
        //    real = Factory;
        //}
        private IFreshProductionUoW GetUoWInstance()
        {
            return new FreshProductionUoW();
            //return _securityUoW;
        }


    }
}
