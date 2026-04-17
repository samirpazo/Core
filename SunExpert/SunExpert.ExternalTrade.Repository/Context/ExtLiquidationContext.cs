using System.Collections.Generic;
using System.Linq;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeContext
    {
        public DataTableAdapter ExtLiquidation_P(DataTableRequest dtr)
        {
            ExtLiquidationCE obj = dtr.GetFilter<ExtLiquidationCE>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "ExtLiquidation_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),

                    SqlHelper.SqlParameter("ExlPackingDate", obj.ExlPackingDate),
                    SqlHelper.SqlParameter("ExlLiquidationDate", obj.ExlLiquidationDate)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<ExtLiquidationCE> list = ObjContext.Translate<ExtLiquidationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }
    }
}
