using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        List<PrfMaterialReceptionTransportCE> PrfMaterialReceptionTransport_search(int RcsID);

    }
}
