using SunExpert.General.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnMassiveRecruitment HmnMassiveRecruitment_I(HmnMassiveRecruitment obj);
        HmnMassiveRecruitmentCE HmnMassiveRecruitment_ByUUID(string UUID);
        DataTableAdapter HmnMassiveRecruitment_P(DataTableRequest dt);
        List<GenPositionCE> HmnMassiveRecruitment_GetAvailablePositions(int CmpID);
    }
}
