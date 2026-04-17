using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.__Module__.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.__Module__.Repository
{
    public partial class __Module__Context
    {
        #region __Prefix____Entity__ Pagination
        public DataTableAdapter __Prefix____Entity___P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "__Prefix____Entity___P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            
            // TODO: Asegurarse que exista la clase List o usar la Entity base
            List<__Prefix____Entity__CE> list = ObjContext.Translate<__Prefix____Entity__CE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region __Prefix____Entity__ List
        public List<__Prefix____Entity__CE> __Prefix____Entity___L()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "__Prefix____Entity___L");
            return ObjContext.Translate<__Prefix____Entity__CE>(reader).ToList();
        }
        #endregion
    }
}