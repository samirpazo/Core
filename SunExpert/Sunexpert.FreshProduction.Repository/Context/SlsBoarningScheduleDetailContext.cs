using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter SlsBoarningScheduleDetail_P(DataTableRequest dt)
        {
            SlsBoarningScheduleDetailCE usr = dt.GetFilter<SlsBoarningScheduleDetailCE>();
            var reader = SqlHelper.ExecuteDataReader(this,
                "SlsBoarningScheduleDetail_P",
                SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("BosID", usr.BosID)

                );


            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SlsBoarningScheduleDetailCE> list = ObjContext.Translate<SlsBoarningScheduleDetailCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;


        }

        public List<SlsBoarningScheduleDetailCE> SlsBoarningScheduleDetail_List(int BosID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "SlsBoarningScheduleDetail_List"
                , SqlHelper.SqlParameter("BosID", BosID));
            List<SlsBoarningScheduleDetailCE> list = ObjContext.Translate<SlsBoarningScheduleDetailCE>(reader).ToList();
            return list;
        }
    }
}
