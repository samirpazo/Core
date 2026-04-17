using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public FrzDistributionBoxesPalletsCE FrzDistributionBoxesPallets_I(FrzDistributionBoxesPalletsCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzDistributionBoxesPallets_I"
                , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
               );

            return ObjContext.Translate<FrzDistributionBoxesPalletsCE>(reader).FirstOrDefault();
        }

        public List<FrzDistributionBoxesPalletsCE> FrzDistributionBoxesPallets_L(FrzDistributionBoxesPalletsCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzDistributionBoxesPallets_L"
            //, SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
            );
            return ObjContext.Translate<FrzDistributionBoxesPalletsCE>(reader).ToList();

        }
        public FrzDistributionBoxesPalletsCE FrzDistributionBoxesPallets_U(FrzDistributionBoxesPalletsCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzDistributionBoxesPallets_U"
                , SqlHelper.SqlParameter("DbpID", obj.DbpID)
                , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
               );

            return ObjContext.Translate<FrzDistributionBoxesPalletsCE>(reader).FirstOrDefault();
        }
        public int FrzDistributionBoxesPallets_RDST(int CipID, int CipIDOrigin, int CountOfDivide, int NumberBoxes, decimal WeightNetBoxes, int UsrUpdateID, int UsrCreateID)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzDistributionBoxesPallets_RDST"
                    , SqlHelper.SqlParameter("CipID", CipID)
                    , SqlHelper.SqlParameter("CipIDOrigin", CipIDOrigin)
                    , SqlHelper.SqlParameter("CountOfDivide", CountOfDivide)
                    , SqlHelper.SqlParameter("NumberBoxes", NumberBoxes)
                    , SqlHelper.SqlParameter("WeightNetBoxes", WeightNetBoxes)
                    , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
                    , SqlHelper.SqlParameter("UsrCreateID", UsrCreateID)
                );
            return 0;
        }
        public int FrzDistributionBoxesPallets_EndProcess(int DbpID, int UsrUpdateID)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzDistributionBoxesPallets_EndProcess"
                    , SqlHelper.SqlParameter("DbpID", DbpID)
                    , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
                );
            return 0;
        }







    }
}
