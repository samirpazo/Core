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

        public DataTableAdapter HmnScheduleWorkerDetail_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnScheduleWorkerDetailFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnScheduleWorkerDetail_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
                   , SqlHelper.SqlParameter("SdwID", filter.SdwID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnScheduleWorkerDetailCE> list = ObjContext.Translate<HmnScheduleWorkerDetailCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<HmnScheduleWorkerDetailCE> HmnScheduleWorkerDetail_L(int SdwID)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnScheduleWorkerDetail_L", SqlHelper.SqlParameter("SdwID", SdwID));
            List<HmnScheduleWorkerDetailCE> list = ObjContext.Translate<HmnScheduleWorkerDetailCE>(reader).ToList();
            return list;
        }
    }
}
