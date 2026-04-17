using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter PrfOrdersProjection_P(DataTableRequest dt);
        PrfReceptionFreshGetCertificateCE PrfOrdersProjection_getCertificate(PrfGetCertificateFilter dt);
    }
}
