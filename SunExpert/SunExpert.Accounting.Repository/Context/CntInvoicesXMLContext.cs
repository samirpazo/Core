using SunExpert.Accounting.Domain.Customize;
using SunExpert.Accounting.Domain.Entity;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Accounting.Repository
{
    public partial class AccountingContext
    {
        public DataTableAdapter CntInvoicesXML_P(DataTableRequest dtr)
        {
            //var filter = dtr.GetFilter<CntInvoicesXML>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "CntInvoicesXML_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
                //SqlHelper.SqlParameter("ChaID", filter.ChaID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<CntInvoicesXML> list = ObjContext.Translate<CntInvoicesXML>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<CntInvoicesXMLDetailCE> CntInvoicesXML_Detail(CntInvoicesXMLCE req)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "CntInvoicesXML_Detail"
               , SqlHelper.SqlParameter("VxmID", req.VxmID)
           );

            return ObjContext.Translate<CntInvoicesXMLDetailCE>(reader).ToList();

        }
    }
}
