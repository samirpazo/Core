using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public DataTableAdapter FrzFruitState_P(DataTableRequest dt)
        {
            FrzFruitStateCE usr = dt.GetFilter<FrzFruitStateCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzFruitState_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzFruitStateCE> list = ObjContext.Translate<FrzFruitStateCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzFruitStateCE> FrzFruitState_L(int TypeCultive)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzFruitState_L",
                    SqlHelper.SqlParameter("TypeCultive", TypeCultive)
                );

            List<FrzFruitStateCE> list = ObjContext.Translate<FrzFruitStateCE>(reader).ToList();

            return list;
        }


    }
}
