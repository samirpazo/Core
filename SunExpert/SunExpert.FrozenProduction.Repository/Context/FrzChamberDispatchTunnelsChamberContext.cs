using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzChamberDispatchTunnelsChamberCE> FrzChamberDispatchTunnelsChamber_List(FrzChamberDispatchTunnelsChamber obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
            this
            , "FrzChamberDispatchTunnelsChamber_List"
            , SqlHelper.SqlParameter("CdtWarehouses", obj.CdtWarehouses));

            List<FrzChamberDispatchTunnelsChamberCE> ListChamber = ObjContext.Translate<FrzChamberDispatchTunnelsChamberCE>(reader).ToList();
            foreach (var item in ListChamber)
            {
                item.tunnelsDetails = getChamberDetails(item);
                item.Pallest = getPallets(item);
            }

            return ListChamber;
        }

        public List<FrzChamberDispatchTunnelsDetailsCE> getChamberDetails(FrzChamberDispatchTunnelsChamberCE item)
        {
            var reader = SqlHelper.ExecuteDataReader(
            this
            , "FrzChamberDispatchTunnelsChamberDetails_List"
            , SqlHelper.SqlParameter("CdtID", item.CdtID));

            return ObjContext.Translate<FrzChamberDispatchTunnelsDetailsCE>(reader).ToList();

        }

        public List<FrzChamberIncomePalletCE> getPallets(FrzChamberDispatchTunnelsChamberCE item)
        {
            var reader = SqlHelper.ExecuteDataReader(
            this
            , "FrzChamberPallest_List"
            , SqlHelper.SqlParameter("CdtID", item.CdtID));

            return ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();
        }



    }
}
