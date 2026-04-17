using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.RepositoryInterface.Repository
{
    public partial interface IExternalTradeRepository
    {
        #region Paginación de orden de venta
        DataTableAdapter ExtSaleOrder_P(DataTableRequest dtr);
        DataTableAdapter ExtSaleOrder_POV(DataTableRequest dtr);
        #endregion

        #region Paginacion de detalle de orden de venta
        List<ExtSaleOrderDetailCE> ExtSaleOrderDetail_SearchByDocentry(ExtSaleOrderCE obj);
        #endregion
        ExtSaleOrderOVCE ExtSaleOrderDetail_OSByDocEntry(ExtSaleOrderOVCE obj);
        List<ExtSaleOrderDefinitionCE> ExtSaleOrder_listSelected(ExtSaleOrderDefinitionCE obj);
        List<ExtSaleOrderDefinitionCE> ExtSaleOrder_listModalSearch(ExtSaleOrderDefinitionCE obj);
        ExtSaleOrderCE ExtSaleOrder_SearchForGuideByDocNum(ExtSaleOrderCE obj);
        string ExtSaleOrder_GetGuiaNumberByDocEntry(int docEntry);
    }
}
