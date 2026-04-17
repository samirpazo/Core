using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfOrdersProjection_P(DataTableRequest dt);
        PrfReceptionFreshGetCertificateCE PrfOrdersProjection_getCertificate(PrfGetCertificateFilter dt);
        PrfOrdersProjection PrfOrdersProjection_I(PrfOrdersProjection dt);

    }
}
