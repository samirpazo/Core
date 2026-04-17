using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzLotUnderObservation_P(DataTableRequest dt)
        {
            FrzLotUnderObservationCE obj = dt.GetFilter<FrzLotUnderObservationCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzLotUnderObservation_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzLotUnderObservationCE> list = ObjContext.Translate<FrzLotUnderObservationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public FrzLotUnderObservationCE FrzLotUnderObservation_U(FrzLotUnderObservationCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                 , "FrzLotUnderObservation_U"
                 , SqlHelper.SqlParameter("RcfID", obj.RcfID)
             );

            FrzLotUnderObservationCE dt = ObjContext.Translate<FrzLotUnderObservationCE>(reader).FirstOrDefault();
            return dt;

        }
    }
}
