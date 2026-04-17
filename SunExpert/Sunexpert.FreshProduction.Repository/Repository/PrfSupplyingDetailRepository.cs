using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrfSupplyingDetail_P(DataTableRequest dt)
        {
            return _DbContext.PrfSupplyingDetail_P(dt);
        }
        public List<PrfSupplyingDetailCE> PrfSupplyingDetail_S(int LlpID, byte TypeDestiny)
        {
            return _DbContext.PrfSupplyingDetail_S(LlpID, TypeDestiny);
        }
    }
}
