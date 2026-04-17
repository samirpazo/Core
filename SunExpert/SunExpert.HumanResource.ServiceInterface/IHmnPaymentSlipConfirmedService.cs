using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnPaymentSlipResultCE HmnPaymentSlipConfirmed_P(DataTableRequest dt);

        List<HmnPaymentSlipListCE> HmnPaymentsConfirmed_L(HmnPaymentSlideConfirmedFilter flt);

        List<HmnTypeDocumentPaymentSlip> HmnTypeDocumentPaymentSlip_L();
    }
}
