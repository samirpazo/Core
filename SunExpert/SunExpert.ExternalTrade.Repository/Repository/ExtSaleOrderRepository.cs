using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {
        #region Paginación de orden de venta
        public DataTableAdapter ExtSaleOrder_P(DataTableRequest dtr)
        {
            return _DbContext.ExtSaleOrder_P(dtr);
        }
        public DataTableAdapter ExtSaleOrder_POV(DataTableRequest dtr)
        {
            return _DbContext.ExtSaleOrder_POV(dtr);
        }
        #endregion

        #region Paginacion de detalle de orden de venta
        public List<ExtSaleOrderDetailCE> ExtSaleOrderDetail_SearchByDocentry(ExtSaleOrderCE obj)
        {
            return _DbContext.ExtSaleOrderDetail_SearchByDocentry(obj);
        }
        #endregion

        public ExtSaleOrderOVCE ExtSaleOrderDetail_OSByDocEntry(ExtSaleOrderOVCE obj)
        {
            return _DbContext.ExtSaleOrderDetail_OSByDocEntry(obj);
        }
        public List<ExtSaleOrderDefinitionCE> ExtSaleOrder_listSelected(ExtSaleOrderDefinitionCE obj)
        {
            return _DbContext.ExtSaleOrder_listSelected(obj);
        }
        public List<ExtSaleOrderDefinitionCE> ExtSaleOrder_listModalSearch(ExtSaleOrderDefinitionCE obj)
        {
            return _DbContext.ExtSaleOrder_listModalSearch(obj);
        }
        public ExtSaleOrderCE ExtSaleOrder_SearchForGuideByDocNum(ExtSaleOrderCE obj)
        {
            return _DbContext.ExtSaleOrder_SearchForGuideByDocNum(obj);
        }

        public string ExtSaleOrder_GetGuiaNumberByDocEntry(int docEntry)
        {
            return _DbContext.ExtSaleOrder_GetGuiaNumberByDocEntry(docEntry);
        }

    }
}
