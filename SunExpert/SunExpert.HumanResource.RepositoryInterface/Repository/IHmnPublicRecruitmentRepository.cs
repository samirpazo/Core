using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.RepositoryInterface.Repository
{
    public partial interface IHumanResourceRepository
    {
        DataTableAdapter HmnPublicRecruitment_P(DataTableRequest dt);
        List<HmnPublicRecruitmentCE> HmnPublicRecruitment_L(int? mrcID = null);
    }
}