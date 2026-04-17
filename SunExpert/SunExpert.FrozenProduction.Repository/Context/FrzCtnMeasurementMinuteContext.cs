using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public int FrzCtnMeasurementMinute_I(FrzCtnMeasurementMinuteCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnMeasurementMinute_I"

                    , SqlHelper.SqlParameter("ClpID", obj.ClpID)
                    , SqlHelper.SqlParameter("CttID", obj.CttID)
                    , SqlHelper.SqlParameter("TrnID", obj.TrnID)
                    , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                    , SqlHelper.SqlParameter("PdgID", obj.PdgID)
                    , SqlHelper.SqlParameter("PgdID", obj.PgdID)
                    , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                    , SqlHelper.SqlParameter("TypeRoll", obj.TypeRoll)
                    , SqlHelper.SqlParameter("CmmHourInitial", obj.CmmHourInitial)
                    , SqlHelper.SqlParameter("CmmHourEnd", obj.CmmHourEnd)
                    , SqlHelper.SqlParameter("CmmNumbersMango", obj.CmmNumbersMango)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );


            return 0;
        }

        public List<FrzCtnMeasurementMinuteCE> FrzCtnMeasurementMinute_P(FrzCtnMeasurementMinuteCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnMeasurementMinute_P"
               , SqlHelper.SqlParameter("PgdID", obj.PgdID)
               , SqlHelper.SqlParameter("TrnID", obj.TrnID)
               );

            return ObjContext.Translate<FrzCtnMeasurementMinuteCE>(reader).ToList();
        }

        public int FrzCtnMeasurementMinute_U(FrzCtnMeasurementMinuteCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnMeasurementMinute_U"

                    , SqlHelper.SqlParameter("CmmID", obj.CmmID)
                    , SqlHelper.SqlParameter("CmmNumbersMango", obj.CmmNumbersMango)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return 0;
        }

    }
}
