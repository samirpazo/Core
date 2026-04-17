using SunExpert.Helper.Plugin;

namespace SunExpert.Quality.Repository
{
    public partial class QualityRepository
    {
        public DataTableAdapter QaRawMaterialSupplier_P(DataTableRequest dtr)
        {
            return _DbContext.QaRawMaterialSupplier_P(dtr);
        }

        //public List<SpcCarrierCE> SpcTrafficViolationCarrier_L()
        //{
        //    return _DbContext.SpcTrafficViolationCarrier_L();
        //}

        //public List<MngDriverVehicleCarrierCE> SpcTrafficViolationVehicle_L(SpcTrafficViolationFilter filter)
        //{
        //    return _DbContext.SpcTrafficViolationVehicle_L(filter);
        //}
    }
}
