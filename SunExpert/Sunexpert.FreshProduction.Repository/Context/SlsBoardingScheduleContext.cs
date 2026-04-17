using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public DataTableAdapter SlsBoardingSchedule_P(DataTableRequest dt)
        {
            SlsBoarningScheduleCE usr = dt.GetFilter<SlsBoarningScheduleCE>();
            var reader = SqlHelper.ExecuteDataReader(this,
                "SlsBoardingSchedule_P",
                SqlHelper.SqlParameter("Length", dt.length)
                 , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("BosDate", usr.BosDate)
                , SqlHelper.SqlParameter("BosUploadDate", usr.BosUploadDate)
                );


            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SlsBoarningScheduleCE> list = ObjContext.Translate<SlsBoarningScheduleCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;


        }


        //public List<SlsBoarningScheduleCE> SlsBoarningScheduleSaleOrder_List(string BosOV)
        //{

        //    var reader = SqlHelper.ExecuteDataReader(
        //        this,
        //       "SlsBoarningScheduleSaleOrder_List",
        //       SqlHelper.SqlParameter("@BosOV", BosOV)
        //       );
        //    List<SlsBoarningScheduleCE> list = ObjContext.Translate<SlsBoarningScheduleCE>(reader).ToList();
        //    return list;
        //}

        public SlsBoarningScheduleCE SlsBoarningScheduleSaleOrder_List(string BosOV)
        {

            var reader = SqlHelper.ExecuteDataReader(
                this,
               "SlsBoarningScheduleSaleOrder_List",
               SqlHelper.SqlParameter("@BosOV", BosOV)
               );
            SlsBoarningScheduleCE list = ObjContext.Translate<SlsBoarningScheduleCE>(reader).FirstOrDefault();
            // return list;
            reader.NextResult();
            if (list != null)
            {
                list.SlsBoarningScheduleDetail = ObjContext.Translate<SlsBoarningScheduleDetailCE>(reader).ToList();
            }
            return list;
        }
    }
}
