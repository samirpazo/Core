using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.Repository
{
    public partial class SaleContext
    {

        public DataTableAdapter SlePackingBoat_P(DataTableRequest dt)
        {

            SlePackingBoatCE pkb = dt.GetFilter<SlePackingBoatCE>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SlePackingBoat_P",
                    SqlHelper.SqlParameter("length", dt.length),
                    SqlHelper.SqlParameter("Start", dt.start),
                    SqlHelper.SqlParameter("Column", dt.orderColumn),
                    SqlHelper.SqlParameter("Dir", dt.orderDir),
                    SqlHelper.SqlParameter("Search", dt.searchText),
                    SqlHelper.SqlParameter("SpwWeek", pkb.SpwWeek)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SlePackingBoatCE> list = ObjContext.Translate<SlePackingBoatCE>(reader).ToList();
            DataTableAdapter da = new DataTableAdapter(dt.draw, list, rt);
            return da;

        }

        public SleDaysWeekCE SleDaysWeek_P(int Week)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SleDaysWeek_P",
                    SqlHelper.SqlParameter("Week", Week)
                );

            SleDaysWeekCE dta = ObjContext.Translate<SleDaysWeekCE>(reader).FirstOrDefault();

            return dta;
        }

    }
}
