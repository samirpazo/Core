using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        DataTableAdapter TasTransportPriceRate_P(DataTableRequest dt);
        List<TasTransportPriceRateCE> TasTransportGetPricesByLocality(TasTransportGetPriceFilter flt);
    }
}
