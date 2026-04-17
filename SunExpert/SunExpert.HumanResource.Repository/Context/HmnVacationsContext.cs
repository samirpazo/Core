using System;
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
        public List<HmnVacationsListCE> HmnVacations_L(string textSearch, byte isAdmin, int NtpID, int PstID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "HmnVacations_L"
                ,SqlHelper.SqlParameter("textSearch", textSearch)
                ,SqlHelper.SqlParameter("isAdmin", isAdmin)
                ,SqlHelper.SqlParameter("NtpID", NtpID)
                ,SqlHelper.SqlParameter("PstID", PstID)
              );

            List<HmnVacationsListCE> list = ObjContext.Translate<HmnVacationsListCE>(reader).ToList();

            return list;
        }
        
        public List<HmnVacationsDetailExcelCE> HmnVacations_LSD(int? PstBossID, DateTime? VcdBeginDate, DateTime? VcdEndDate)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "HmnVacations_LSD"
                , SqlHelper.SqlParameter("PstBossID", PstBossID)
                ,SqlHelper.SqlParameter("VcdBeginDate", VcdBeginDate)
                ,SqlHelper.SqlParameter("VcdEndDate", VcdEndDate)
              );

            List<HmnVacationsDetailExcelCE> list = ObjContext.Translate<HmnVacationsDetailExcelCE>(reader).ToList();

            return list;
        }
        
        public List<HmnVacationsExcelCE> HmnVacations_LS(HmnVacationsReportFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "HmnVacations_LS"
                , SqlHelper.SqlParameter("VcdBeginDate", filter.VcdBeginDate)
                ,SqlHelper.SqlParameter("VcdEndDate", filter.VcdEndDate)
                ,SqlHelper.SqlParameter("VcdYear", filter.VcdYear)
              );

            List<HmnVacationsExcelCE> list = ObjContext.Translate<HmnVacationsExcelCE>(reader).ToList();

            return list;
        }

        public List<HmnVacationsListEventCE> HmnVacations_LE(DateTime firstFormattedDate, DateTime lastFormattedDate, int isAdmin, int PstID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "HmnVacations_LE"
                , SqlHelper.SqlParameter("firstFormattedDate", firstFormattedDate)
                , SqlHelper.SqlParameter("lastFormattedDate", lastFormattedDate)
                , SqlHelper.SqlParameter("isAdmin", isAdmin)
                , SqlHelper.SqlParameter("PstID", PstID)
              );

            List<HmnVacationsListEventCE> list = ObjContext.Translate<HmnVacationsListEventCE>(reader).ToList();

            return list;
        }

        public DataTableAdapter HmnVacations_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnVacationsFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnVacations_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("AreID", filter.AreID),
                    SqlHelper.SqlParameter("FormType", filter.FormType),
                    SqlHelper.SqlParameter("FormTypeAll", filter.FormTypeAll),
                    SqlHelper.SqlParameter("VctBeginDate", filter.VctBeginDate),
                    SqlHelper.SqlParameter("VctEndDate", filter.VctEndDate),
                    SqlHelper.SqlParameter("isAdmin", filter.isAdmin),
                    SqlHelper.SqlParameter("PstID", filter.PstID),
                    SqlHelper.SqlParameter("Flag", filter.Flag),
                    SqlHelper.SqlParameter("NtpID", filter.NtpID),
                    SqlHelper.SqlParameter("UnProgrammed", filter.UnProgrammed),
                    SqlHelper.SqlParameter("VctStatusRRHH", filter.VctStatusRRHH)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnVacationsCE> list = ObjContext.Translate<HmnVacationsCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
    }
}
