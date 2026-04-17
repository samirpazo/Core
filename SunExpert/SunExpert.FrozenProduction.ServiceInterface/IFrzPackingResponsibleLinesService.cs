using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzPackingLinesOutProcess FrzPackingResponsibleLines_Save(FrzPackingLinesOutProcess obj);
        List<FrzPackingResponsibleLinesDetailCE> FrzPackingResponsibleLines_L(FrzPackingResponsibleLinesDetailCE obj);
        List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_L(FrzPackingResponsibleLinesCE obj);
        FrzPackingResponsibleLinesCE FrzPackingResponsibleLinesDetail_I(FrzPackingResponsibleLinesCE obj);
        List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_LR(FrzPackingResponsibleLinesCE obj);
        FrzPackingResponsibleLinesCE FrzPackingResponsibleLinesDetail_U(FrzPackingResponsibleLinesCE obj);

    }
}
