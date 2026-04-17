using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_I(FrzMaturationTunnelPalletReEntry obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationTunnelPalletReEntry_I",
                    SqlHelper.SqlParameter("MtpID", obj.MtpID),
                    SqlHelper.SqlParameter("MptQuantityJaba", obj.MptQuantityJaba),
                    SqlHelper.SqlParameter("MptWeight", obj.MptWeight),
                    SqlHelper.SqlParameter("MptWeightOld", obj.MptWeightOld),
                    SqlHelper.SqlParameter("FtsID", obj.FtsID),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );

            return obj;
        }

        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_U(FrzMaturationTunnelPalletReEntry obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationTunnelPalletReEntry_U",
                    SqlHelper.SqlParameter("MprID", obj.MprID),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID),
                    SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                );

            return obj;
        }


        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_Entry(FrzMaturationTunnelPalletReEntry obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationTunnelPalletReEntry_Entry",
                    SqlHelper.SqlParameter("MprID", obj.MprID),
                    SqlHelper.SqlParameter("MtpID", obj.MtpID),
                    SqlHelper.SqlParameter("MptWeight", obj.MptWeight),
                    SqlHelper.SqlParameter("MptQuantityJaba", obj.MptQuantityJaba),
                    SqlHelper.SqlParameter("LlpID", obj.LlpID),
                    SqlHelper.SqlParameter("FtsID", obj.FtsID),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );

            return obj;
        }

    }
}
