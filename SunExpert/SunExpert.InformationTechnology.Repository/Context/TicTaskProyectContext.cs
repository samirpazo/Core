using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {
        #region Paginacion
        public DataTableAdapter TicTaskProyect_P(DataTableRequest dt, int requestID)
        {
            TicTaskProyectFilter filter = dt.GetFilter<TicTaskProyectFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicTaskProyect_P"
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

            List<TicTaskProyectCE> list = ObjContext.Translate<TicTaskProyectCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
    }
}
