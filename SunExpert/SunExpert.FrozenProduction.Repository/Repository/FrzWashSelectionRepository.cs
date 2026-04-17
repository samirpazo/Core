using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        #region Paginación
        public DataTableAdapter FrzWashSelection_P(DataTableRequest dt)
        {
            return _DbContext.FrzWashSelection_P(dt);
        }
        #endregion


        #region Listar todos los lotes que estan siendo calibrados
        public List<FrzReceptionFrozenSapCE> FrzWashSelection_LotCalibratedToday(FrzWashSelectionCE obj)
        {
            return _DbContext.FrzWashSelection_LotCalibratedToday(obj);
        }
        #endregion


        #region Obtener datos para ReportePdf
        public FrzWashSelectionHeadReportCE FrzWashSelection_ReportPdf(FrzWashSelectionCE dr)
        {
            return _DbContext.FrzWashSelection_ReportPdf(dr);
        }
        #endregion

    }
}
