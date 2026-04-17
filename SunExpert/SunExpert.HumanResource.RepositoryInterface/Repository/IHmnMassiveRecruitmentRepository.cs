using SunExpert.General.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.HumanResource.RepositoryInterface.Repository
{
    public partial interface IHumanResourceRepository
    {
        // Massive Recruitment
        HmnMassiveRecruitmentCE HmnMassiveRecruitment_ByUUID(string UUID);
        DataTableAdapter HmnMassiveRecruitment_P(DataTableRequest dt);
        List<GenPositionCE> HmnMassiveRecruitment_GetAvailablePositions(int CmpID);
    }
}
