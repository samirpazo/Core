using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {


        List<PrfCoolingChamberCE> PrfCoolingChamber_L(PrfCoolingChamberFilter obj);


        #region Paginación
        DataTableAdapter PrfCoolingChamber_P(DataTableRequest dtr);
        #endregion

        #region Cooling Chamber - Cargar Informacion de Pallet en Camara
        PrfCoolingChamberCE PrfCoolingChamberPalletInCamera_S(PrfCoolingChamberFilter obj);
        #endregion


        #region reporte - distribución de pallets y medida de temperatura en tunel
        DataTable PrfDistributionPalletTemperatureTunnelReport(int ChaID);
        #endregion


        #region reporte - Control de temperatura en camara de producto terminado
        DataTable PrfControlTemperatureChamberProductFinishReport(int ChaID);
        #endregion


        #region - Reporte de productividad de tunel
        List<PrfCoolingChamberBatchExcelCE> PrfCoolingChamberBatch_Report(PrfCoolingChamberBatchFilter obj);
        #endregion


    }
}
