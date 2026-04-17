using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    //internal class PrfChamberRowsContext
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfChamberRows_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<PrfChamberRows>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfChamberRows_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("ChaID", filter.ChaID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfChamberRows> list = ObjContext.Translate<PrfChamberRows>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<PrfChamberRows> PrfChamberRows_L(PrfChamberRows filter)
        {

            var reader = SqlHelper.ExecuteDataReader(
               this,
               "PrfChamberRows_L"
               , SqlHelper.SqlParameter("ChaID", filter.ChaID)
               //, SqlHelper.SqlParameter("Date", date)
               );

            var list = ObjContext.Translate<PrfChamberRows>(reader).ToList();

            return list;
        }
    }
}
