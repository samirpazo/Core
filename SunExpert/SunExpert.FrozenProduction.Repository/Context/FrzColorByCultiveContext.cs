using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public DataTableAdapter FrzColorByCultive_P(DataTableRequest dt)
        {
            FrzColorByCultiveCE usr = dt.GetFilter<FrzColorByCultiveCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzColorByCultive_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzColorByCultiveCE> list = ObjContext.Translate<FrzColorByCultiveCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzColorByCultiveCE> FrzColorByCultive_L(FrzColorByCultiveCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzColorByCultive_L"
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                );

            List<FrzColorByCultiveCE> list = ObjContext.Translate<FrzColorByCultiveCE>(reader).ToList();
            return list;
        }

    }
}
