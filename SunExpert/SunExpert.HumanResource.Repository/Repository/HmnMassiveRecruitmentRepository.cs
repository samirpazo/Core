using SunExpert.General.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceRepository
    {
        #region Massive Recruitment
        public DataTableAdapter HmnMassiveRecruitment_P(DataTableRequest dt)
        {
            return _DbContext.HmnMassiveRecruitment_P(dt);
        }

        public HmnMassiveRecruitmentCE HmnMassiveRecruitment_ByUUID(string UUID)
        {
            return _DbContext.HmnMassiveRecruitment_ByUUID(UUID);
        }

        public List<GenPositionCE> HmnMassiveRecruitment_GetAvailablePositions(int CmpID)
        {
            return _DbContext.HmnMassiveRecruitment_GetAvailablePositions(CmpID);
        }
        #endregion
    }
}
