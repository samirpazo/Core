using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region GenDefinition
        public DataTableAdapter GenDefinitionByPagination(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenDefinition_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenDefinition> list = ObjContext.Translate<GenDefinition>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<GenDefinition> GenDefinitionList()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenDefinition_List"
            );

            List<GenDefinition> list = ObjContext.Translate<GenDefinition>(reader).ToList();
            return list;
        }
        #endregion

        #region GenDefinitionDetail
        public DataTableAdapter GenDefinitionDetailByPagination(DataTableRequest dt, GenDefinitionDetailCE ded)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenDefinitionDetailCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DefId", ded.DefID)
                , SqlHelper.SqlParameter("DgrID", ded.DgrID)
                    , SqlHelper.SqlParameter("SecStatus", ded.SecStatus)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenDefinitionDetailCE> list = ObjContext.Translate<GenDefinitionDetailCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<GenDefinitionDetailCE> GenDefinitionDetailCEByGroup(GenDefinitionDetailCE ded)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenDefinitionDetailCE_Group"
                , SqlHelper.SqlParameter("DefID", ded.DefID)
                , SqlHelper.SqlParameter("DgrID", ded.DgrID)
            );
            List<GenDefinitionDetailCE> list = ObjContext.Translate<GenDefinitionDetailCE>(reader).ToList();
            return list;

        }

        #endregion


    }
}
