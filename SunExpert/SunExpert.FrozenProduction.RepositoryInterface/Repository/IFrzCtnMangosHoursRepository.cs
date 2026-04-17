using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        int FrzCtnMangosHours_I(FrzCtnMangosHoursCE obj);

        int FrzCtnMangosHours_U(FrzCtnMangosHoursCE obj);

        List<FrzCtnMangosHoursCE> FrzCtnMangosHours_P(FrzCtnMangosHoursCE obj);
    }
}
