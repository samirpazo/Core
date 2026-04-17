using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    //internal class IReceptionPlantService
    public partial interface ITechnicalAssistanceService
    {
        List<TasReceptionFreshCE> PrfReceptionPlant_L(TasReceptionFreshCE dr);
        List<LgsReferralGuideCE> TasReceptionPlantList_Data(string RegSerie, string RegNumber);
    }
}
