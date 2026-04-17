using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region GenDefinitionGroup
        public DataTableAdapter GenDefinitionGroupByPagination(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenDefinitionGroup_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenDefinitionGroup> list = ObjContext.Translate<GenDefinitionGroup>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<GenDefinitionGroup> GenDefinitionGroupList(int GrpID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenDefinitionGroup_ListHouseHoldAllowance"
                , SqlHelper.SqlParameter("DgrID", GrpID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenDefinitionGroup> list = ObjContext.Translate<GenDefinitionGroup>(reader).ToList();

            return list;
        }
        #endregion

    }
}
