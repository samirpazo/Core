using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        #region Paginación
        DataTableAdapter FrzDisinfectedSelection_P(DataTableRequest dt);
        #endregion

        #region Guardar FrzDisinfectedSelecion
        FrzDisinfectedSelection FrzDisinfectedSelection_Save(FrzDisinfectedSelection obj);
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
