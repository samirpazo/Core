using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        DataTableAdapter FrzDisinfectedPallet_P(DataTableRequest dr);

        List<FrzDisinfectedPalletCE> FrzDisinfectedPalletSelection_P();
        FrzDisinfectedPallet FrzDisinfectedPallet_Save(FrzDisinfectedPallet obj);
        List<FrzDisinfectedPalletCE> FrzDisinfectedPallet_List();

        FrzDisinfectedPallet FrzDisinfectedPalletSelection_I(FrzDisinfectedPallet obj);

        #region Obtener datos para ReportePdf
        FrzDisinfectedPalletSelectionHeadReportCE FrzDisinfectedPalletSelection_ReportPdf(FrzDisinfectedPalletCE dr);
        #endregion


    }
}
