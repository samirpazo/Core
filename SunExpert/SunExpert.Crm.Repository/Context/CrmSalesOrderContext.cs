using SunExpert.Crm.Domain.Customize;
using SunExpert.Crm.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Crm.Repository
{
    public partial class CrmContext
    {
        public DataTableAdapter CrmSalesOrder_P(DataTableRequest obj)
        {
            var filter = obj.GetFilter<CrmSalesOrderFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "CrmSalesOrder_P",
                SqlHelper.SqlParameter("length", obj.length),
                SqlHelper.SqlParameter("Start", obj.start),
                SqlHelper.SqlParameter("Column", obj.orderColumn),
                SqlHelper.SqlParameter("Dir", obj.orderDir),
                SqlHelper.SqlParameter("Search", obj.searchText),
                SqlHelper.SqlParameter("DocStatus", filter.DocStatus),
                SqlHelper.SqlParameter("DocDateBegin", filter.DocDateBegin),
                SqlHelper.SqlParameter("DocDateEnd", filter.DocDateEnd),
                SqlHelper.SqlParameter("CardCode", filter.CardCode)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            var list = ObjContext.Translate<CrmSalesOrderCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(obj.draw, list, rt);
            return dta;
        }

        public List<CrmSalesOrderCE> CrmSalesOrder_getTracking(CrmSalesOrderCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "CrmSalesOrder_getTracking",
                SqlHelper.SqlParameter("DocEntry", obj.DocEntry),
                SqlHelper.SqlParameter("DocNum", obj.DocNum)
            );
            var list = ObjContext.Translate<CrmSalesOrderCE>(reader).ToList();
            return list;
        }
    }
}
