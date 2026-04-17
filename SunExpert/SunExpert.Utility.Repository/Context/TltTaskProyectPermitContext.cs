using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityContext
    {
        #region Paginacion
        public DataTableAdapter TltTaskProyectPermit_P(DataTableRequest dt)
        {
            TltTaskProyectPermitFilter filter = dt.GetFilter<TltTaskProyectPermitFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TltTaskProyectPermit_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("TkpID", filter.TkpID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TltTaskProyectPermitCE> list = ObjContext.Translate<TltTaskProyectPermitCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
        public void SaveAllPermit(int TkpID, byte TypeNivelUsr, string usrs, int update)
        {
            SqlHelper.ExecuteSqlCommand(this
               , "TltTaskProyectPermitAS"
               , SqlHelper.SqlParameter("TkpID", TkpID)
               , SqlHelper.SqlParameter("TypeNivelUsr", TypeNivelUsr)
                 , SqlHelper.SqlParameter("Users", usrs)
                   , SqlHelper.SqlParameter("UsrUpdate", update)
           );
        }
    }
}
