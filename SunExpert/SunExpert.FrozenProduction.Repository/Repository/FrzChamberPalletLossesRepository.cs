using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public FrzChamberDispatchTunnelsCE FrzChamberPalletLosses_L(FrzChamberPalletLossesCE obj)
        {
            return _DbContext.FrzChamberPalletLosses_L(obj);
        }
        public int FrzChamberPalletLosses_I(FrzChamberIncomePalletDetailCE obj)
        {
            return _DbContext.FrzChamberPalletLosses_I(obj);
        }
        public DataTableAdapter FrzChamberPalletLosses_P(DataTableRequest dt)
        {
            return _DbContext.FrzChamberPalletLosses_P(dt);
        }
        public List<FrzChamberPalletLossesCE> FrzIncomePalletAreaChamber_L(FrzChamberPalletLossesCE obj)
        {
            return _DbContext.FrzIncomePalletAreaChamber_L(obj);
        }
    }
}
