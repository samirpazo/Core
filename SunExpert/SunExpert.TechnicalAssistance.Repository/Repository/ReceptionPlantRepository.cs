using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    //ReceptionPlantRepository

    public partial class TechnicalAssistanceRepository
    {
        public List<TasReceptionFreshCE> PrfReceptionPlant_L(TasReceptionFreshCE obj)
        {
            return _DbContext.PrfReceptionPlant_L(obj);
        }

        public List<LgsReferralGuideCE> TasReceptionPlantList_Data(string RegSerie, string RegNumber)
        {
            return _DbContext.TasReceptionPlantList_Data(RegSerie, RegNumber);
        }

    }
}
