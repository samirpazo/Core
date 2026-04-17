using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public int FrzIncomePalletObservedChamber_I(FrzIncomePalletObservedChamberCE obj)
        {
            return _DbContext.FrzIncomePalletObservedChamber_I(obj);
        }

        public DataTableAdapter FrzIncomePalletObservedChamber_P(DataTableRequest dr)
        {
            return _DbContext.FrzIncomePalletObservedChamber_P(dr);
        }

        public int FrzIncomePalletObservedChamber_U(FrzIncomePalletObservedChamberCE obj)
        {
            return _DbContext.FrzIncomePalletObservedChamber_U(obj);
        }
        public FrzIncomePalletObservedChamberCE FrzIncomePalletObservedChamber_Edit(FrzIncomePalletObservedChamberCE obj)
        {
            return _DbContext.FrzIncomePalletObservedChamber_Edit(obj);
        }



    }
}
