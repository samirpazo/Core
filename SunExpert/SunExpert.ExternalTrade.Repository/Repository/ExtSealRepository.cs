using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {
        public DataTableAdapter ExtSeal_P(DataTableRequest dtr)
        {
            return _DbContext.ExtSeal_P(dtr);
        }

        public List<ExtSealCE> ExtSeal_search(string SalNumber)
        {
            return _DbContext.ExtSeal_search(SalNumber);
        }
    }
}
