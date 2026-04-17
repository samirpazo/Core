using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzIncomePalletAreaChamber_P(DataTableRequest dr);

        int FrzIncomePalletAreaChamber_I(FrzIncomePalletChamberAreaCE obj);

        int FrzIncomePalletAreaChamber_U(FrzIncomePalletChamberAreaCE obj);

        //int FrzPackingAssingBingToTable_Repackaging(FrzIncomePalletChamberAreaCE obj);
        List<FrzChamberIncomePalletCE> FrzIncomePalletAreaChamber_returnPallet(FrzIncomePalletChamberAreaCE obj);
        List<FrzChamberIncomePalletCE> FrzChamberIncomePallet_searchpallet(FrzChamberIncomePallet obj);

    }
}
