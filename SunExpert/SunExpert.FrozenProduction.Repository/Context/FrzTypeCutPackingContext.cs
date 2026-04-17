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
        public DataTableAdapter FrzTypeCutPacking_P(DataTableRequest dt)
        {
            FrzTypeCutPackingCE ft = dt.GetFilter<FrzTypeCutPackingCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzTypeCutPacking_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCut", ft.TypeCut)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzTypeCutPackingCE> list = ObjContext.Translate<FrzTypeCutPackingCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzTypeCutPackingCE> FrzTypeCutPacking_L(FrzTypeCutPacking obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzTypeCutPacking_P"

                , SqlHelper.SqlParameter("TypeCut", obj.TypeCut)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzTypeCutPackingCE> list = ObjContext.Translate<FrzTypeCutPackingCE>(reader).ToList();
            return list;

        }
    }
}
