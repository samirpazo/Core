using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Sale.Repository
{
    public partial class SaleContext
    {
        public DataTableAdapter SleStatement_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<SleStatementFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SleStatement_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("Exist", filter.Exist),
                    SqlHelper.SqlParameter("DateBegin", filter.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", filter.DateEnd)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SleStatementCE> list = ObjContext.Translate<SleStatementCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

    }
}
