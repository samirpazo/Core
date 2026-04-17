using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public int FrzPackingCreateBins_I(FrzPackingCreateBinsCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzPackingCreateBins_I"
                    , SqlHelper.SqlParameter("TrnID", obj.TrnID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );
            return 0;
        }

        public List<FrzPackingCreateBinsCE> FrzPackingCreateBins_L(FrzPackingCreateBinsCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "FrzPackingCreateBins_L"
                , SqlHelper.SqlParameter("TrnID", obj.TrnID));

            return ObjContext.Translate<FrzPackingCreateBinsCE>(reader).ToList();
        }

        public int FrzPackingAssembleBins_I(FrzPackingCreateBinsCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzPackingAssembleBins_I"
                    , SqlHelper.SqlParameter("FasID", obj.FasID)
                    , SqlHelper.SqlParameter("PcbID", obj.PcbID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return 0;
        }

        public List<FrzPackingCreateBinsCE> FrzPackingAssembleBins_P(FrzPackingCreateBinsCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "FrzPackingAssembleBins_P"
                , SqlHelper.SqlParameter("PcbID", obj.PcbID));

            return ObjContext.Translate<FrzPackingCreateBinsCE>(reader).ToList();
        }

        public int FrzPackingAssembleBins_U(FrzPackingCreateBinsCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzPackingAssembleBins_U"
                    , SqlHelper.SqlParameter("PabID", obj.PabID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return 0;
        }

        public int FrzPackingAssingBingToTable_AssignBins(FrzPackingCreateBinsCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzPackingAssingBingToTable_AssignBins"
                    , SqlHelper.SqlParameter("PwpID", obj.PwpID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("PcbID", obj.PcbID)
                );


            return 0;
        }

        public int FrzPackingCreateBins_U(FrzPackingCreateBinsCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzPackingCreateBins_U"
                    , SqlHelper.SqlParameter("PcbID", obj.PcbID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return 0;
        }

    }
}
