using SunExpert.TechnicalAssistance.Repository;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService : ITechnicalAssistanceService
    {




        //public TechnicalAssistanceService()
        //{
        //    //    _securityUoW = securityUoW;
        //}



        private ITechnicalAssistanceUoW GetUoWInstance()
        {
            return new TechnicalAssistanceUow();
            //return _securityUoW;
        }
    }
}
