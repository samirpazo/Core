using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnHoursReport_P(DataTableRequest dt)
        {
            HmnHoursReportFilter obj = dt.GetFilter<HmnHoursReportFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnHoursReport_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("HrtBeginDate", obj.HrtBeginDate)
               , SqlHelper.SqlParameter("HrtEndDate", obj.HrtEndDate)
               , SqlHelper.SqlParameter("AreID", obj.AreID)
               , SqlHelper.SqlParameter("HrtDocument", obj.HrtDocument)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnHoursReportCE> list = ObjContext.Translate<HmnHoursReportCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }

        public List<HmnHoursReportCE> HmnHoursReport_L(HmnHoursReportFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnHoursReport_L"
                    , SqlHelper.SqlParameter("HrtBeginDate", filter.HrtBeginDate)
                    , SqlHelper.SqlParameter("HrtEndDate", filter.HrtEndDate)
                    , SqlHelper.SqlParameter("AreID", filter.AreID)
                    , SqlHelper.SqlParameter("HrtDocument", filter.HrtDocument)
                );

            List<HmnHoursReportCE> list = ObjContext.Translate<HmnHoursReportCE>(reader).ToList();

            return list;
        }

        public List<HmnHoursReportExcelCE> HmnHoursReport_LD(string HrtDocument, DateTime? HrtBeginDate, DateTime? HrtEndDate)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnHoursReport_LD"
                    , SqlHelper.SqlParameter("HrtDocument", HrtDocument)
                    , SqlHelper.SqlParameter("HrtBeginDate", HrtBeginDate)
                    , SqlHelper.SqlParameter("HrtEndDate", HrtEndDate)
                );

            List<HmnHoursReportExcelCE> list = ObjContext.Translate<HmnHoursReportExcelCE>(reader).ToList();

            return list;
        }
    }
}



