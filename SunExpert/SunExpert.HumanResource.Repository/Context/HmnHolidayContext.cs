using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnHoliday_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<HmnHolidayFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnHoliday_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("HldDate", filter.HldDate)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnHolidayCE> list = ObjContext.Translate<HmnHolidayCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }

        public DataTable HmnHoliday_assign(DataTable WkrIDs,DateTime date,decimal hoursQuantity, int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnHoliday_Assign"
                , SqlHelper.SqlParameter("Ids", WkrIDs)
                , SqlHelper.SqlParameter("date", date)
                , SqlHelper.SqlParameter("hoursQuantity", hoursQuantity)
                , SqlHelper.SqlParameter("RequestID", requestID)
            );
            DataTable result = new DataTable();
            result.Load(reader);
            return result;
        }
    }
}
