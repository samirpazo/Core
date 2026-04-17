using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzPackingResponsibleLinesDetailCE> FrzPackingResponsibleLines_L(FrzPackingResponsibleLinesDetailCE obj);

        //
        List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_L(FrzPackingResponsibleLinesCE obj);
        FrzPackingResponsibleLinesCE FrzPackingResponsibleLinesDetail_I(FrzPackingResponsibleLinesCE obj);
        List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_LR(FrzPackingResponsibleLinesCE obj);
        FrzPackingResponsibleLinesCE FrzPackingResponsibleLinesDetail_U(FrzPackingResponsibleLinesCE obj);

    }
}
