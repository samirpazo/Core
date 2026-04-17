using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        DataTableAdapter TasConfigurationPriceTransport_P(DataTableRequest dt);
        TasConfigurationPriceTransport TasConfigurationPriceTransport_S(TasConfigurationPriceTransport obj);
        TasTransportGetPriceCE TasTransportGetPrice(TasTransportGetPriceFilter flt);
    }
}
