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
        public DataTableAdapter FrzPackingWorkStation_P(DataTableRequest dt)
        {
            FrzAssemblyBigBox usr = dt.GetFilter<FrzAssemblyBigBox>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzPackingWorkStation_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzPackingWorkStationCE> list = ObjContext.Translate<FrzPackingWorkStationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzPackingWorkStationCE> FrzPackingWorkStation_L(FrzPackingWorkStation fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzPackingWorkStation_L"
               );

            List<FrzPackingWorkStationCE> list = ObjContext.Translate<FrzPackingWorkStationCE>(reader).ToList();

            return list;
        }
    }
}
