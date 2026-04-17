using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        #region Paginado
        public DataTableAdapter FrzConditioningRole_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzConditioningRole_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzConditioningRoleCE> list = ObjContext.Translate<FrzConditioningRoleCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        public List<FrzConditioningRoleCE> FrzConditioningRole_L(FrzConditioningRoleCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzConditioningRole_L"
               , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               );

            return ObjContext.Translate<FrzConditioningRoleCE>(reader).ToList();
        }
    }
}
