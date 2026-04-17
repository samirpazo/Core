using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.RepositoryInterface.Repository
{
    public partial interface IHumanResourceRepository
    {
        DataTableAdapter HmnPublicRecruitmentContactEvent_P(DataTableRequest dt);
        List<HmnPublicRecruitmentContactEventCE> HmnPublicRecruitmentContactEvent_L();
    }
}