using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public List<PrfMaterialReceptionTransportCE> PrfMaterialReceptionTransport_search(int RcsID)
        {
            return _DbContext.PrfMaterialReceptionTransport_search(RcsID);
        }
    }
}
