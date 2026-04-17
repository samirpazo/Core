using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        #region Paginación
        public DataTableAdapter FrzDisinfectedSelection_P(DataTableRequest dt)
        {
            return _DbContext.FrzDisinfectedSelection_P(dt);
        }
        #endregion


        #region Listar lotes recepcionados y calibrados
        public List<FrzLotReceptionCalibratedCE> FrzLotReceptionCalibrated_L()
        {
            return _DbContext.FrzLotReceptionCalibrated_L();
        }
        #endregion


        #region Paginar todas las parihuelas que estan siendo calibradas ahora
        public DataTableAdapter FrzLotProdCalibratedSupply_PagToday(DataTableRequest dt)
        {
            return _DbContext.FrzLotProdCalibratedSupply_PagToday(dt);

        }
        #endregion


        #region List
        public List<FrzDisinfectedSelectionCE> FrzDisinfectedSelection_L(FrzDisinfectedSelectionCE obj)
        {
            return _DbContext.FrzDisinfectedSelection_L(obj);
        }
        #endregion


        #region Obtener datos para ReportePdf
        public FrzDisinfectedSelectionHeadReportCE FrzDisinfectedSelection_ReportPdf(FrzDisinfectedSelectionCE dr)
        {
            return _DbContext.FrzDisinfectedSelection_ReportPdf(dr);
        }
        #endregion

    }
}
