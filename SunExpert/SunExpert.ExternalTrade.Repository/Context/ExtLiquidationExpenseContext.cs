using System.Collections.Generic;
using System.Linq;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeContext
    {
        public DataTableAdapter ExtLiquidationExpense_P(DataTableRequest dtr)
        {
            ExtLiquidationExpenseCE obj = dtr.GetFilter<ExtLiquidationExpenseCE>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "ExtLiquidationExpense_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),

                    SqlHelper.SqlParameter("EleClientName", obj.EleClientName)
            //SqlHelper.SqlParameter("ExlLiquidationDate", obj.ExlLiquidationDate)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<ExtLiquidationExpenseCE> list = ObjContext.Translate<ExtLiquidationExpenseCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }
    }
}
