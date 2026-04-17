using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzPackingLinesGroupCE> FrzPackingLinesGroup_L(FrzPackingLinesGroupCE obj)
        {
            return _DbContext.FrzPackingLinesGroup_L(obj);
        }


        public int FrzPackingLinesGroupStatus_U(int PlgID, int PloID, int UsrCreateID, int UsrUpdateID)
        {
            return _DbContext.FrzPackingLinesGroupStatus_U(PlgID, PloID, UsrCreateID, UsrUpdateID);
        }

    }
}
