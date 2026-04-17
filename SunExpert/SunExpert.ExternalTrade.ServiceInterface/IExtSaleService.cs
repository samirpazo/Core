using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {
        ExtSeal ExtSeal_S(ExtSeal obj);
        DataTableAdapter ExtSeal_P(DataTableRequest dr);
        List<ExtSealCE> ExtSeal_search(string SalNumber);
    }
}