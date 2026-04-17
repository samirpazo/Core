using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        public DataTableAdapter FrzLotProductionSelectionPalletDefect_P(DataTableRequest dt)
        {
            return _DbContext.FrzLotProductionSelectionPalletDefect_P(dt);
        }


        public List<FrzLotProductionSelectionPalletDefectCE> FrzLotProductionSelectionPalletDefect_L(FrzLotProductionSelectionPalletDefectCE obj)
        {
            return _DbContext.FrzLotProductionSelectionPalletDefect_L(obj);
        }

    }
}
