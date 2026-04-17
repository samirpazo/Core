using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasTransportPriceRate_P(DataTableRequest dt)
        {
            return _DbContext.TasTransportPriceRate_P(dt);
        }

        public List<TasTransportPriceRateCE> TasTransportGetPricesByLocality(TasTransportGetPriceFilter flt)
        {
            return _DbContext.TasTransportGetPricesByLocality(flt);
        }

    }
}
