using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        FrzLotProductionSelectionPalletDefect FrzLotProductionSelectionPalletDefect_Save(FrzLotProductionSelectionPalletDefect obj);


        List<FrzLotProductionSelectionPalletDefectCE> FrzLotProductionSelectionPalletDefect_L(FrzLotProductionSelectionPalletDefectCE obj);

        DataTableAdapter FrzLotProductionSelectionPalletDefect_P(DataTableRequest dr);

    }
}
