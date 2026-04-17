using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        List<PrfMaterialReceptionTransportCE> PrfMaterialReceptionTransport_search(int RcsID);

        PrfMaterialReceptionTransport PrfMaterialReceptionTransport_save(PrfMaterialReceptionTransport obj);

    }
}
