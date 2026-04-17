using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public int FrzCtnMangosHours_I(FrzCtnMangosHoursCE obj)
        {
            return _DbContext.FrzCtnMangosHours_I(obj);
        }

        public int FrzCtnMangosHours_U(FrzCtnMangosHoursCE obj)
        {
            return _DbContext.FrzCtnMangosHours_U(obj);
        }

        public List<FrzCtnMangosHoursCE> FrzCtnMangosHours_P(FrzCtnMangosHoursCE obj)
        {
            return _DbContext.FrzCtnMangosHours_P(obj);
        }


    }
}
