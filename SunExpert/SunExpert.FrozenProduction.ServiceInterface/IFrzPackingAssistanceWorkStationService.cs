using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzPackingAssistanceWorkStation FrzPackingAssistanceWorkStation_Save(FrzPackingAssistanceWorkStation fas);

        List<FrzPackingAssistanceWorkStation> FrzPackingAssistanceWorkStation_saveassistance(List<FrzPackingAssistanceWorkStation> listobj);
    }
}
