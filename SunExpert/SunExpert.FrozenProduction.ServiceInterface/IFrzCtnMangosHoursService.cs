using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        int FrzCtnMangosHours_I(FrzCtnMangosHoursCE obj);

        int FrzCtnMangosHours_U(FrzCtnMangosHoursCE obj);
        List<FrzCtnMangosHoursCE> FrzCtnMangosHours_P(FrzCtnMangosHoursCE obj);
    }
}
