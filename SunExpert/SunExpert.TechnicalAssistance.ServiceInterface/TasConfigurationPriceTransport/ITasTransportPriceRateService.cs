using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        DataTableAdapter TasTransportPriceRate_P(DataTableRequest dt);
        TasTransportPriceRate TasTransportPriceRate_S(TasTransportPriceRate obj);
        List<TasTransportPriceRateCE> TasTransportGetPricesByLocality(TasTransportGetPriceFilter flt);
    }
}
