using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzDisinfectedPallet_P(DataTableRequest dt)
        {
            return _DbContext.FrzDisinfectedPallet_P(dt);
        }


        public List<FrzDisinfectedPalletCE> FrzDisinfectedPalletSelection_P()
        {
            return _DbContext.FrzDisinfectedPalletSelection_P();
        }

        public List<FrzDisinfectedPalletCE> FrzDisinfectedPallet_List()
        {
            return _DbContext.FrzDisinfectedPallet_List();
        }

        public FrzDisinfectedPallet FrzDisinfectedPalletSelection_I(FrzDisinfectedPallet obj)
        {
            return _DbContext.FrzDisinfectedPalletSelection_I(obj);
        }

        #region Actualizar datos de pallet desinfectado - Desinfección II
        public FrzDisinfectedPallet FrzDisinfectedPalletSelection_U(FrzDisinfectedPallet obj)
        {
            return _DbContext.FrzDisinfectedPalletSelection_U(obj);
        }
        #endregion


        #region Obtener datos para ReportePdf
        public FrzDisinfectedPalletSelectionHeadReportCE FrzDisinfectedPalletSelection_ReportPdf(FrzDisinfectedPalletCE dr)
        {
            return _DbContext.FrzDisinfectedPalletSelection_ReportPdf(dr);
        }
        #endregion


    }
}
