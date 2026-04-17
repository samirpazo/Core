using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        #region Paginación
        DataTableAdapter FrzWashSelection_P(DataTableRequest dt);
        #endregion

        #region Listar todos los lotes que estan siendo calibrados
        List<FrzReceptionFrozenSapCE> FrzWashSelection_LotCalibratedToday(FrzWashSelectionCE obj);
        #endregion


        #region Obtener datos para ReportePdf
        FrzWashSelectionHeadReportCE FrzWashSelection_ReportPdf(FrzWashSelectionCE dr);
        #endregion

    }
}
