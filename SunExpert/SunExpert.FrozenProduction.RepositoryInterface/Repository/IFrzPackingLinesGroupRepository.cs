using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzPackingLinesGroupCE> FrzPackingLinesGroup_L(FrzPackingLinesGroupCE obj);

        int FrzPackingLinesGroupStatus_U(int PlgID, int PlpID, int UsrCreateID, int UsrUpdateID);
    }
}
