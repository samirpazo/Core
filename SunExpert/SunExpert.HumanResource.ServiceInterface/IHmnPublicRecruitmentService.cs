using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnPublicRecruitment HmnPublicRecruitment_Save(HmnPublicRecruitment obj);
        DataTableAdapter HmnPublicRecruitment_P(DataTableRequest dt);
        List<HmnPublicRecruitmentCE> HmnPublicRecruitment_L(int? mrcID = null);
    }
}