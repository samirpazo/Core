using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnPublicRecruitmentContactEvent HmnPublicRecruitmentContactEvent_Save(HmnPublicRecruitmentContactEvent obj);
        DataTableAdapter HmnPublicRecruitmentContactEvent_P(DataTableRequest dt);
        List<HmnPublicRecruitmentContactEventCE> HmnPublicRecruitmentContactEvent_L();
    }
}