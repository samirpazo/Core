using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        DataTableAdapter TasConfigurationPriceTransport_P(DataTableRequest dt);
        TasTransportGetPriceCE TasTransportGetPrice(TasTransportGetPriceFilter flt);
    }
}
