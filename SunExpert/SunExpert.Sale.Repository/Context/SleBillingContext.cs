using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.Repository
{
    public partial class SaleContext
    {
        public DataTableAdapter SleBilling_P(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SleBilling_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SleBillingCE> list = ObjContext.Translate<SleBillingCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

    }
}
