using System.Collections.Generic;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    //internal interface IReceptionPlantRepository
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        List<TasReceptionFreshCE> PrfReceptionPlant_L(TasReceptionFreshCE obj);
        List<LgsReferralGuideCE> TasReceptionPlantList_Data(string RegSerie, string RegNumber);
    }
}
