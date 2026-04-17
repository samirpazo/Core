using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public DataTableAdapter FrzDiscardDefectCultive_P(DataTableRequest dt)
        {
            FrzDiscardDefectCultiveCE usr = dt.GetFilter<FrzDiscardDefectCultiveCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzDiscardDefectCultive_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzDiscardDefectCultiveCE> list = ObjContext.Translate<FrzDiscardDefectCultiveCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<FrzDiscardDefectCultiveCE> FrzDiscardDefectCultive_L(FrzDiscardDefectCultiveCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzDiscardDefectCultive_L"
               , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               );

            return ObjContext.Translate<FrzDiscardDefectCultiveCE>(reader).ToList();
        }

    }
}
