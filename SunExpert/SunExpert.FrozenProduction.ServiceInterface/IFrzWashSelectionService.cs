using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        #region Paginación
        DataTableAdapter FrzWashSelection_P(DataTableRequest dt);
        #endregion


        #region Listar todos los lotes que estan siendo calibrados
        List<FrzReceptionFrozenSapCE> FrzWashSelection_LotCalibratedToday(FrzWashSelectionCE obj);
        #endregion

        #region Guardar FrzDisinfectedSelecion
        FrzWashSelection FrzWashSelection_Save(FrzWashSelection obj);
        #endregion


        #region Obtener datos para ReportePdf
        FrzWashSelectionHeadReportCE FrzWashSelection_ReportPdf(FrzWashSelectionCE dr);
        #endregion

    }
}
