using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        FrzChamberPalletDispatchCE FrzChamberPalletDispatch_I(FrzChamberPalletDispatchCE obj);
        /*List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_L(FrzPackingResponsibleLinesCE obj);*/
        DataTableAdapter FrzChamberPalletDispatch_P(DataTableRequest dr);
    }
}
