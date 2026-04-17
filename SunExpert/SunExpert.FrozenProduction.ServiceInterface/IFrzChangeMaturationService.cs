using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        int FrzChangeMaduration_Save(int IDMaturationj, int IDPallet, int type, int LlpID, int requestID, int TypeStateMp, int TypeCultive, int VrtID);
        int FrzChangeMaduration_Save_Group(List<FrzMaturationTunnelPalletCE> objs, int IDPallet, int type, int requestID, int TypeStateMp);

    }
}
