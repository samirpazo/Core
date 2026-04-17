using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public List<PrfCoolingChamberCE> PrfCoolingChamber_L(PrfCoolingChamberFilter obj)
        {
            return _DbContext.PrfCoolingChamber_L(obj);
        }

        #region Cooling Chamber - Cargar Informacion de Pallet en Camara
        public PrfCoolingChamberCE PrfCoolingChamberPalletInCamera_S(PrfCoolingChamberFilter obj)
        {
            return _DbContext.PrfCoolingChamberPalletInCamera_S(obj);
        }
        #endregion

        #region Paginación
        public DataTableAdapter PrfCoolingChamber_P(DataTableRequest dtr)
        {
            return _DbContext.PrfCoolingChamber_P(dtr);
        }
        #endregion


        #region reporte - distribución de pallets y medida de temperatura en tunel
        public DataTable PrfDistributionPalletTemperatureTunnelReport(int ChaID)
        {
            return _DbContext.PrfDistributionPalletTemperatureTunnelReport(ChaID);
        }
        #endregion

        #region reporte - Control de temperatura en camara de producto terminado
        public DataTable PrfControlTemperatureChamberProductFinishReport(int ChaID)
        {
            return _DbContext.PrfControlTemperatureChamberProductFinishReport(ChaID);
        }
        #endregion


        #region - Reporte de productividad de tunel
        public List<PrfCoolingChamberBatchExcelCE> PrfCoolingChamberBatch_Report(PrfCoolingChamberBatchFilter obj)
        {
            return _DbContext.PrfCoolingChamberBatch_Report(obj);
        }
        #endregion


    }
}
