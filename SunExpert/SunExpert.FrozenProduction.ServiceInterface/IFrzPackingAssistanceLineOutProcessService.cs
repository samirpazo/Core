using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzPackingAssistanceLineOutProcess FrzPackingAssistanceLineOutProcess_Save(FrzPackingAssistanceLineOutProcess fas);

        List<FrzPackingAssistanceLineOutProcess> FrzPackingAssistanceLineOutProcess_saveassistance(List<FrzPackingAssistanceLineOutProcess> listobj);
        List<FrzPackingAssistanceLineOutProcess> FrzPackingAssistanceLineOutProcess_savetransfer(List<FrzPackingAssistanceLineOutProcess> listobj);

    }
}
