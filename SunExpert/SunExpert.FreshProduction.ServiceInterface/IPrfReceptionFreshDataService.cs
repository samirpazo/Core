using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        List<PrfReceptionFreshData> getDataPrfReceptionFresh_L(int RcfID);
        List<PrfTasProducerData> getDataTasProducer_L(string PrsDocumentNumber);
        PrfReceptionFreshDataUpdate updatePrfReceptionFresh_U(PrfReceptionFreshDataUpdate objAlbaran);
    }
}
