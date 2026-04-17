using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {

        public DataTableAdapter HmnScheduleWorker_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnScheduleWorkerFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnScheduleWorker_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
                    , SqlHelper.SqlParameter("WkrID", filter.WkrID)
                   , SqlHelper.SqlParameter("SdwDateIni", filter.SdwDateIni)
                   , SqlHelper.SqlParameter("SdwDateEnd", filter.SdwDateEnd)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnScheduleWorkerCE> list = ObjContext.Translate<HmnScheduleWorkerCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<HmnScheduleWorker> HmnScheduleWorker_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnScheduleWorker_L");
            List<HmnScheduleWorker> list = ObjContext.Translate<HmnScheduleWorker>(reader).ToList();
            return list;
        }
    }
}
