using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain;

namespace SunExpert.Sale.Repository
{
    public partial class SaleContext
    {
        public DataTableAdapter SleProjectionWeekDetail_P(DataTableRequest dtr)
        {

            SleProjectionWeekDetailCE usr = dtr.GetFilter<SleProjectionWeekDetailCE>();

            var reader = SqlHelper.ExecuteDataReader(this, "SleProjectionWeekDetail_P",
                SqlHelper.SqlParameter("Length", dtr.length),
                SqlHelper.SqlParameter("Start", dtr.start),
                SqlHelper.SqlParameter("Column", dtr.orderColumn),
                SqlHelper.SqlParameter("Dir", dtr.orderDir),
                SqlHelper.SqlParameter("Search", dtr.searchText),
                SqlHelper.SqlParameter("SpwID", usr.SpwID)
                          );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<SleProjectionWeekDetailCE> list = ObjContext.Translate<SleProjectionWeekDetailCE>(reader).ToList();
            DataTableAdapter da = new DataTableAdapter(dtr.draw, list, rt);
            return da;
        }
    }
}
