using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzLotProductionSelectionPalletDefect_P(DataTableRequest dt);

        List<FrzLotProductionSelectionPalletDefectCE> FrzLotProductionSelectionPalletDefect_L(FrzLotProductionSelectionPalletDefectCE obj);


    }
}
