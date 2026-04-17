using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        List<HmnDigitalConsentAriCE> HmnDigitalConsentAri_L(HmnDigitalConsentAriFilter obj);
    }
}
