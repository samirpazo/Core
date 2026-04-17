using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnReportAriStartCE> HmnReportAriStart_L(HmnReportAriStartFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnReportAriStart_L"
                    , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                    , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                    , SqlHelper.SqlParameter("Status", obj.Status)
                    , SqlHelper.SqlParameter("Search", obj.Search)
                    , SqlHelper.SqlParameter("AreID", obj.AreID)
                    , SqlHelper.SqlParameter("TypeTurno", obj.TypeTurno)
                    , SqlHelper.SqlParameter("GngID", obj.GngID)
                    , SqlHelper.SqlParameter("TypePayroll", obj.TypePayroll)
                );

            List<HmnReportAriStartCE> list = ObjContext.Translate<HmnReportAriStartCE>(reader).ToList();

            return list;
        }
    }
}



