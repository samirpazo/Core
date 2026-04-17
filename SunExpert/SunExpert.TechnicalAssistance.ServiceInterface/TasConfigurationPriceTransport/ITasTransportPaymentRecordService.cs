using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        DataTableAdapter TasTransportPaymentRecord_P(DataTableRequest dt);
        TasTransportPaymentRecord TasTransportPaymentRecord_S(TasTransportPaymentRecord obj);
        List<TasTransportPaymentRecord> TasTransportPaymentRecord_Massive(List<TasTransportPaymentRecord> obj);
    }
}
