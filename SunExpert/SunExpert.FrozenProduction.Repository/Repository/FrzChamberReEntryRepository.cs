using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        /*public List<FrzChamberReEntryCE> FrzChamberPrePackingDispatch_L(FrzChamberReEntryCE obj)
        {
            return _DbContext.FrzChamberPrePackingDispatch_L(obj);
        }
        public FrzChamberReEntryCE FrzChamberReEntry_I(FrzChamberReEntryCE obj)
        {
            return _DbContext.FrzChamberReEntry_I(obj);
        }*/
        public FrzChamberReEntryCE FrzChamberReEntryPallet_I(FrzChamberReEntryCE obj)
        {
            return _DbContext.FrzChamberReEntryPallet_I(obj);
        }
        public List<FrzChamberReEntryCE> FrzChamberReEntryPallet_L(FrzChamberReEntryCE obj)
        {
            return _DbContext.FrzChamberReEntryPallet_L(obj);
        }
        public FrzChamberReEntryCE FrzChamberReEntryPallet_U(FrzChamberReEntryCE obj)
        {
            return _DbContext.FrzChamberReEntryPallet_U(obj);
        }
        public DataTableAdapter FrzChamberReEntry_P(DataTableRequest dt)
        {
            return _DbContext.FrzChamberReEntry_P(dt);
        }
        public List<FrzChamberReEntryCE> TasVariety_List(FrzChamberReEntryCE obj)
        {
            return _DbContext.TasVariety_List(obj);
        }

    }
}
