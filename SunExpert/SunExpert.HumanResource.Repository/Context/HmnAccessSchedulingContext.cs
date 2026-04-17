using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTable HmnAccessSchedulingReport(DataTableRequest dt, HmnAccessSchedulingCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnAccessScheduling_Report",
             SqlHelper.SqlParameter("AcsBegin", obj.AcsBegin)
                     , SqlHelper.SqlParameter("AcsEnd", obj.AcsEnd)
                 , SqlHelper.SqlParameter("AreID", obj.AreID)

           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTableAdapter HmnAccessSchedulingPagination(DataTableRequest dt, HmnAccessSchedulingCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnAccessScheduling_List"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)

                 , SqlHelper.SqlParameter("AcsBegin", filter.AcsBegin)
                   , SqlHelper.SqlParameter("AcsEnd", filter.AcsEnd)
                   , SqlHelper.SqlParameter("PstID", filter.PstID)
                     , SqlHelper.SqlParameter("AreID", filter.AreID)

           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnAccessSchedulingCE> list = ObjContext.Translate<HmnAccessSchedulingCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
