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
        public DataTableAdapter FrzObservationsPacking_P(DataTableRequest dt)
        {
            FrzObservationsPackingCE ap = dt.GetFilter<FrzObservationsPackingCE>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzObservationsPacking_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeGroup", ap.TypeGroup)
                , SqlHelper.SqlParameter("TypeSubGroup", ap.TypeSubGroup)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzObservationsPackingCE> list = ObjContext.Translate<FrzObservationsPackingCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzObservationsPackingCE> FrzObservationsPacking_List(FrzObservationsPacking dr)
        {

            var reader = SqlHelper.ExecuteDataReader(
                this,
                    "FrzObservationsPacking_List"

               , SqlHelper.SqlParameter("TypeGroup", dr.TypeGroup)
               , SqlHelper.SqlParameter("TypeSubGroup", dr.TypeSubGroup)
            );

            return ObjContext.Translate<FrzObservationsPackingCE>(reader).ToList();
        }
    }
}
