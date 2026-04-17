using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Filter;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {
        #region Paginación Entregas
        DataTableAdapter ExtDelivery_P(DataTableRequest dtr);
        #endregion

        #region Pallets Entrega
        List<ExtDeliveryPalletCE> ExtDeliveryPallets_L(ExtSaleOrderFilter flt);
        #endregion

        #region Summary Entrega
        List<ExtDeliverySummaryCE> ExtDeliverySummary_L(ExtSaleOrderFilter flt);
        #endregion

        #region Detalle Entrega
        List<ExtDeliveryDetailCE> ExtDeliveryDetail_L(ExtSaleOrderFilter flt);
        #endregion

        #region Reporte Entrega
        DataTable ExtDeliveryDetail_R(ExtSaleOrderFilter filter);
        #endregion

        #region Reporte por Contenedor Entrega
        ExtDeliveryReportContainerCE ExtDeliveryDetail_RContainer(ExtSaleOrderFilter dtr);
        MemoryStream ExtDeliveryDetail_RContainer_Excel(ExtSaleOrderFilter dtr);
        #endregion
    }
}
