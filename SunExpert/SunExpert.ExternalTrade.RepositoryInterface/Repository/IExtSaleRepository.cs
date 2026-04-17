using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.RepositoryInterface.Repository
{
    public partial interface IExternalTradeRepository
    {
        DataTableAdapter ExtSeal_P(DataTableRequest dtr);
        List<ExtSealCE> ExtSeal_search(string SalNumber);
    }
}
