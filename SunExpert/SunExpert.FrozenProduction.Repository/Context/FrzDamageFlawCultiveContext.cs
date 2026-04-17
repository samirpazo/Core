using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public DataTableAdapter FrzDamageFlawCultive_P(DataTableRequest dt)
        {
            FrzDamageFlawCultiveCE usr = dt.GetFilter<FrzDamageFlawCultiveCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzDamageFlawCultive_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzDamageFlawCultiveCE> list = ObjContext.Translate<FrzDamageFlawCultiveCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzDamageFlawCultiveCE> FrzDamageFlawCultive_L(FrzDamageFlawCultiveCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzDamageFlawCultive_L"
                , SqlHelper.SqlParameter("TypeCultive", dt.TypeCultive)
                );

            List<FrzDamageFlawCultiveCE> list = ObjContext.Translate<FrzDamageFlawCultiveCE>(reader).ToList();

            return list;
        }

    }
}
