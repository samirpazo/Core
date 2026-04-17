using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        List<FrzProductionGroupDetailCE> FrzProductionGroupDetailByID_L(FrzProductionGroupDetailCE obj);

        int FrzCtnAssignTypeRoll_UPD(FrzProductionGroupDetailCE obj);
    }
}
