using SunExpert.Helper.Plugin;
using SunExpert.Quality.Domain.Entity;

namespace SunExpert.Quality.ServiceInterface
{
    public partial interface IQualityService
    {
        DataTableAdapter QaRawMaterialSupplier_P(DataTableRequest dtr);
        QaRawMaterialSupplier QaRawMaterialSupplier_S(QaRawMaterialSupplier obj);
        //List<SpcCarrierCE> SpcTrafficViolationCarrier_L();
        //List<MngDriverVehicleCarrierCE> SpcTrafficViolationVehicle_L(SpcTrafficViolationFilter filter);
    }
}
