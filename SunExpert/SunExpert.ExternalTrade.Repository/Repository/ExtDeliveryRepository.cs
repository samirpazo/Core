using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Filter;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {
        #region Paginación Entregas
        public DataTableAdapter ExtDelivery_P(DataTableRequest dtr)
        {
            return _DbContext.ExtDelivery_P(dtr);
        }
        #endregion


        #region Pallets Entrega
        public List<ExtDeliveryPalletCE> ExtDeliveryPallets_L(ExtSaleOrderFilter flt)
        {
            return _DbContext.ExtDeliveryPallets_L(flt);
        }
        #endregion

        #region Summary Entrega
        public List<ExtDeliverySummaryCE> ExtDeliverySummary_L(ExtSaleOrderFilter flt)
        {
            return _DbContext.ExtDeliverySummary_L(flt);
        }
        #endregion

        #region Detalle Entrega
        public List<ExtDeliveryDetailCE> ExtDeliveryDetail_L(ExtSaleOrderFilter flt)
        {
            return _DbContext.ExtDeliveryDetail_L(flt);
        }
        #endregion

        #region Reporte Entrega
        public DataTable ExtDeliveryDetail_R(ExtSaleOrderFilter filter)
        {
            return _DbContext.ExtDeliveryDetail_R(filter);
        }
        #endregion

        #region Reporte por Contenedor Entrega
        public ExtDeliveryReportContainerCE ExtDeliveryDetail_RContainer(ExtSaleOrderFilter dtr)
        {
            return _DbContext.ExtDeliveryDetail_RContainer(dtr);
        }
        #endregion
    }
}
