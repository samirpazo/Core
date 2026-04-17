using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {
        public List<ExtLiquidationDetailCE> ExtLiquidationDetail_search(int ExlID)
        {
            return _DbContext.ExtLiquidationDetail_search(ExlID);
        }
    }
}
