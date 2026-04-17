using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        FrzChamberPalletDispatchCE FrzChamberPalletDispatch_I(FrzChamberPalletDispatchCE obj);
        DataTableAdapter FrzChamberPalletDispatch_P(DataTableRequest dr);

        /*List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_L(FrzPackingResponsibleLinesCE obj);*/
    }
}
