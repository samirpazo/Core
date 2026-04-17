using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzPackingAssistanceLineInProcess FrzPackingAssistanceLineInProcess_Save(FrzPackingAssistanceLineInProcess fas);

        List<FrzPackingAssistanceLineInProcess> FrzPackingAssistanceLineInProcess_saveassistance(List<FrzPackingAssistanceLineInProcess> listobj);
        List<FrzPackingAssistanceLineInProcess> FrzPackingAssistanceLineInProcess_savetransfer(List<FrzPackingAssistanceLineInProcess> listobj);

    }
}
