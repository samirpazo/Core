using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        #region Paginación
        DataTableAdapter FrzDisinfectedSelection_P(DataTableRequest dt);
        #endregion


        #region Listar lotes recepcionados y calibrados
        List<FrzLotReceptionCalibratedCE> FrzLotReceptionCalibrated_L();
        #endregion


        #region Paginar todas las parihuelas que estan siendo calibradas ahora
        DataTableAdapter FrzLotProdCalibratedSupply_PagToday(DataTableRequest dt);
        #endregion


        #region List
        List<FrzDisinfectedSelectionCE> FrzDisinfectedSelection_L(FrzDisinfectedSelectionCE obj);
        #endregion


        #region Obtener datos para ReportePdf
        FrzDisinfectedSelectionHeadReportCE FrzDisinfectedSelection_ReportPdf(FrzDisinfectedSelectionCE dr);
        #endregion

    }
}
