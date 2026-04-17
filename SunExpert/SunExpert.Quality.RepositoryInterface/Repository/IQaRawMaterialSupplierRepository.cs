using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.Quality.RepositoryInterface
{
    public partial interface IQualityRepository
    {
        DataTableAdapter QaRawMaterialSupplier_P(DataTableRequest dtr);
        //List<SpcCarrierCE> SpcTrafficViolationCarrier_L();
        //List<MngDriverVehicleCarrierCE> SpcTrafficViolationVehicle_L(SpcTrafficViolationFilter filter);
    }
}
