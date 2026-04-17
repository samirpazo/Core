using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzTypeExitCategory_P(DataTableRequest dt)
        {
            FrzTypeExitCategoryCE usr = dt.GetFilter<FrzTypeExitCategoryCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzCtnExitCategory_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            //, SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzTypeExitCategoryCE> list = ObjContext.Translate<FrzTypeExitCategoryCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzTypeExitCategoryCE> FrzProductionCategoryID_L(FrzTypeExitCategoryCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzProductionCategoryID_L"
               , SqlHelper.SqlParameter("TypeCultive", obj.typeCultive)
               );

            return ObjContext.Translate<FrzTypeExitCategoryCE>(reader).ToList();
        }

        public List<FrzTypeExitCategoryCE> FrzProductionCategoryID_LExit(FrzTypeExitCategoryCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnExitCategory_Lexit"
               );

            return ObjContext.Translate<FrzTypeExitCategoryCE>(reader).ToList();
        }
    }
}
