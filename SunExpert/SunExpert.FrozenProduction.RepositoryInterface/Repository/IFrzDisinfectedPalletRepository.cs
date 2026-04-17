using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzDisinfectedPallet_P(DataTableRequest dt);

        List<FrzDisinfectedPalletCE> FrzDisinfectedPalletSelection_P();

        List<FrzDisinfectedPalletCE> FrzDisinfectedPallet_List();

        FrzDisinfectedPallet FrzDisinfectedPalletSelection_I(FrzDisinfectedPallet obj);

        #region Actaulizar datos de pallet desinfectado - Desinfeccion II
        FrzDisinfectedPallet FrzDisinfectedPalletSelection_U(FrzDisinfectedPallet obj);
        #endregion


        #region Obtener datos para ReportePdf
        FrzDisinfectedPalletSelectionHeadReportCE FrzDisinfectedPalletSelection_ReportPdf(FrzDisinfectedPalletCE dr);
        #endregion


    }
}
