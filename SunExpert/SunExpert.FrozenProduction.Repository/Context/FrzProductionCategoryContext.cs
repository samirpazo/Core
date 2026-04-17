using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext

    {
        public DataTableAdapter FrzProductionCategory_P(DataTableRequest dt)
        {
            FrzProductionCategory usr = dt.GetFilter<FrzProductionCategory>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzProductionCategory_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzProductionCategoryCE> list = ObjContext.Translate<FrzProductionCategoryCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzTypeExitCategoryCE> FrzProductionCategory_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzProductionCategory_L"
                //, SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                );

            List<FrzTypeExitCategoryCE> list = ObjContext.Translate<FrzTypeExitCategoryCE>(reader).ToList();
            return list;
        }
    }
}
