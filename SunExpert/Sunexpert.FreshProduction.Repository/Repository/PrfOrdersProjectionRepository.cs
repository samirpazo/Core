using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrfOrdersProjection_P(DataTableRequest dt)
        {
            return _DbContext.PrfOrdersProjection_P(dt);
        }
        public PrfReceptionFreshGetCertificateCE PrfOrdersProjection_getCertificate(PrfGetCertificateFilter dt)
        {
            return _DbContext.PrfOrdersProjection_getCertificate(dt);
        }
    }
}
