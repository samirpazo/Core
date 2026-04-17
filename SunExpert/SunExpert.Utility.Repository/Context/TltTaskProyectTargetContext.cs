using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Entity;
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
        public DataTableAdapter TltTaskProyectTarget_P(DataTableRequest dt)
        {
            TltTaskProyectTarget filter = dt.GetFilter<TltTaskProyectTarget>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TltTaskProyectTarget_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
            , SqlHelper.SqlParameter("TkpID", filter.TkpID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TltTaskProyectTarget> list = ObjContext.Translate<TltTaskProyectTarget>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
