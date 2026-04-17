using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        #region Listar pallets que han sido particionados y pueden ser unidos
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_ListPartition(int LlpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzLotProductionSelectionPalletSend_ListPartition",
                SqlHelper.SqlParameter("LlpID", LlpID)
            );

            return ObjContext.Translate<FrzLotProductionSelectionPalletSendCE>(reader).ToList();
        }
        #endregion


        #region Unir pallets en un solo
        public void FrzMatureBalancePallet_JoinPalletsTunnel(FrzMatureBalancePalletFilter obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzMatureBalancePallet_JoinPalletsTunnel",
                    SqlHelper.SqlParameter("LlpID", obj.LlpIDString),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID),
                    SqlHelper.SqlParameter("Destiny", obj.Destiny),
                    SqlHelper.SqlParameter("LlpIDRepresentative", obj.LlpIDRepresentative),
                    SqlHelper.SqlParameter("RcfIDRepresentative", obj.RcfIDRepresentative),
                    SqlHelper.SqlParameter("TypePallet", obj.TypePallet)


                );
        }
        #endregion

    }
}
