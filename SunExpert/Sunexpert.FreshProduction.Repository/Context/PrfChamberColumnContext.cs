using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    //internal class PrfChamberColumnContext
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfChamberColumn_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<PrfChamberColumn>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfChamberColumn_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("ChaID", filter.ChaID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfChamberColumn> list = ObjContext.Translate<PrfChamberColumn>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<PrfChamberColumn> PrfChamberColumn_L(PrfChamberColumn filter)
        {

            var reader = SqlHelper.ExecuteDataReader(
               this,
               "PrfChamberColumn_L"
               , SqlHelper.SqlParameter("ChaID", filter.ChaID)
               //, SqlHelper.SqlParameter("Date", date)
               );

            var list = ObjContext.Translate<PrfChamberColumn>(reader).ToList();

            return list;
        }
    }
}
