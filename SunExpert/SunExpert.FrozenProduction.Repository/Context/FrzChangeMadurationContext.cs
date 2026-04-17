using SunExpert.Framework.Sql;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public int FrzChangeMaduration_Save(int IDMaturation, int IDPallet, int type, int LlpID, int requestID, int TypeStateMp, int TypeCultive, int VrtID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzChangeMaduration_ReEntry",
                    SqlHelper.SqlParameter("IDMaturation", IDMaturation),
                    SqlHelper.SqlParameter("IDPallet", IDPallet),
                    SqlHelper.SqlParameter("TypePallet", type),
                    SqlHelper.SqlParameter("LlpID", LlpID),
                    SqlHelper.SqlParameter("UsrCreateID", requestID),
                    SqlHelper.SqlParameter("TypeStateMp", TypeStateMp),
                    SqlHelper.SqlParameter("TypeCultive", TypeCultive),
                    SqlHelper.SqlParameter("VrtID", VrtID)
                );

            return 0;
        }
    }
}
