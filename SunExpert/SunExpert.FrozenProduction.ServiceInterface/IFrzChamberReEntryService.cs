using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        /*List<FrzChamberReEntryCE> FrzChamberPrePackingDispatch_L(FrzChamberReEntryCE obj);
        FrzChamberReEntryCE FrzChamberReEntry_I(FrzChamberReEntryCE obj);*/

        FrzChamberReEntryCE FrzChamberReEntryPallet_I(FrzChamberReEntryCE obj);
        List<FrzChamberReEntryCE> FrzChamberReEntryPallet_L(FrzChamberReEntryCE obj);
        FrzChamberReEntryCE FrzChamberReEntryPallet_U(FrzChamberReEntryCE obj);
        DataTableAdapter FrzChamberReEntry_P(DataTableRequest dt);
        List<FrzChamberReEntryCE> TasVariety_List(FrzChamberReEntryCE obj);
        FrzChamberReEntry FrzChamberReEntry_I(FrzChamberReEntry obj);

    }
}
