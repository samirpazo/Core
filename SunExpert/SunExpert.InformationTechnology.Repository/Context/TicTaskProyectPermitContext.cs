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
        public DataTableAdapter TicTaskProyectPermit_P(DataTableRequest dt)
        {
            TicTaskProyectPermitFilter filter = dt.GetFilter<TicTaskProyectPermitFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicTaskProyectPermit_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("TkpID", filter.TkpID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicTaskProyectPermitCE> list = ObjContext.Translate<TicTaskProyectPermitCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
        public void SaveAllPermit(int TkpID, byte TypeNivelUsr, string usrs, int update)
        {
            SqlHelper.ExecuteSqlCommand(this
               , "TicTaskProyectPermitAS"
               , SqlHelper.SqlParameter("TkpID", TkpID)
               , SqlHelper.SqlParameter("TypeNivelUsr", TypeNivelUsr)
                 , SqlHelper.SqlParameter("Users", usrs)
                   , SqlHelper.SqlParameter("UsrUpdate", update)
           );
        }
    }
}
