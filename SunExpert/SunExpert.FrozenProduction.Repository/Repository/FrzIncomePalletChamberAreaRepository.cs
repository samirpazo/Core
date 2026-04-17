using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzIncomePalletAreaChamber_P(DataTableRequest dr)
        {
            return _DbContext.FrzIncomePalletAreaChamber_P(dr);
        }

        public int FrzIncomePalletAreaChamber_I(FrzIncomePalletChamberAreaCE obj)
        {
            return _DbContext.FrzIncomePalletAreaChamber_I(obj);
        }
        public int FrzIncomePalletAreaChamber_U(FrzIncomePalletChamberAreaCE obj)
        {
            return _DbContext.FrzIncomePalletAreaChamber_U(obj);
        }

        //public int FrzPackingAssingBingToTable_Repackaging(FrzIncomePalletRepackingCE obj)
        //{
        //    return _DbContext.FrzPackingAssingBingToTable_Repackaging(obj);
        //}
        public List<FrzChamberIncomePalletCE> FrzIncomePalletAreaChamber_returnPallet(FrzIncomePalletChamberAreaCE obj)
        {
            return _DbContext.FrzIncomePalletAreaChamber_returnPallet(obj);
        }

        public List<FrzChamberIncomePalletCE> FrzChamberIncomePallet_searchpallet(FrzChamberIncomePallet obj)
        {
            return _DbContext.FrzChamberIncomePallet_searchpallet(obj);
        }

    }
}
