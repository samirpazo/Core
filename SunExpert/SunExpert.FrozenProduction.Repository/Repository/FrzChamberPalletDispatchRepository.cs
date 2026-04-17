using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public FrzChamberPalletDispatchCE FrzChamberPalletDispatch_I(FrzChamberPalletDispatchCE obj)
        {
            return _DbContext.FrzChamberPalletDispatch_I(obj);
        }

        public DataTableAdapter FrzChamberPalletDispatch_P(DataTableRequest dr)
        {
            return _DbContext.FrzChamberPalletDispatch_P(dr);
        }

        /*public List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_L(FrzPackingResponsibleLinesCE obj)
        {
            return _DbContext.FrzPackingResponsibleLinesDetail_L(obj);
        }*/


    }
}
