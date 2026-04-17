using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityContext
    {
        public DataTableAdapter TltTaskProyect_P(DataTableRequest dt, int requestID)
        {
            TltTaskProyectFilter filter = dt.GetFilter<TltTaskProyectFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TltTaskProyect_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    //, SqlHelper.SqlParameter("PrsID", filter.PrsID)
                    //, SqlHelper.SqlParameter("IsAdmin", filter.IsAdmin)
                    //, SqlHelper.SqlParameter("TkpPriority", filter.TkpPriority)
                    , SqlHelper.SqlParameter("TkpStatus", filter.TkpStatus)
                    //, SqlHelper.SqlParameter("DateBegin", filter.DateBegin)
                    //, SqlHelper.SqlParameter("DateEnd", filter.DateEnd)
                    , SqlHelper.SqlParameter("AreID", filter.AreID)
            , SqlHelper.SqlParameter("UsrCreateID", requestID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TltTaskProyectCE> list = ObjContext.Translate<TltTaskProyectCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
