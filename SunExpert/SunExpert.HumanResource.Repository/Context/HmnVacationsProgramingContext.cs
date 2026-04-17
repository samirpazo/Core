using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnVacationsPrograming_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnVacationsProgramingFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnVacationsPrograming_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("AreID", filter.AreID),
                    SqlHelper.SqlParameter("isAdmin", filter.isAdmin),
                    SqlHelper.SqlParameter("PstID", filter.PstID),
                    SqlHelper.SqlParameter("NtpID", filter.NtpID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnVacationsProgramingCE> list = ObjContext.Translate<HmnVacationsProgramingCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public HmnVacationsProgramingApproved HmnVacationsProgramingApproved_S(HmnVacationsProgramingApproved dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnVacationsProgramingApproved_S",
                    SqlHelper.SqlParameter("VctDays", dtr.VctDays),
                    SqlHelper.SqlParameter("VctPeriod", dtr.VctPeriod),
                    SqlHelper.SqlParameter("PrsDocumentNumber", dtr.PrsDocumentNumber),
                    SqlHelper.SqlParameter("UsrCreateID", dtr.UsrCreateID)
            );

            return ObjContext.Translate<HmnVacationsProgramingApproved>(reader).FirstOrDefault();
        }
        
        public HmnVacationsProgramingApprovedDetail HmnVacationsProgramingApprovedDetail_S(HmnVacationsProgramingApprovedDetail dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnVacationsProgramingApprovedDetail_S",
                    SqlHelper.SqlParameter("VcdDays", dtr.VcdDays),
                    SqlHelper.SqlParameter("VctPeriod", dtr.VctPeriod),
                    SqlHelper.SqlParameter("PrsDocumentNumber", dtr.PrsDocumentNumber),
                    SqlHelper.SqlParameter("UsrCreateID", dtr.UsrCreateID),
                    SqlHelper.SqlParameter("VcdDateInit", dtr.VcdDateInit),
                    SqlHelper.SqlParameter("VcdDateEnd", dtr.VcdDateEnd),
                    SqlHelper.SqlParameter("VcdObservation", dtr.VcdObservation)
            );

            return ObjContext.Translate<HmnVacationsProgramingApprovedDetail>(reader).FirstOrDefault();
        }
    }
}
