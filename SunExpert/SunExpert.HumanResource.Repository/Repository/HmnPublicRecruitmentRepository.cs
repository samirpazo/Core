using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceRepository
    {
        public DataTableAdapter HmnPublicRecruitment_P(DataTableRequest dt)
        {
            return _DbContext.HmnPublicRecruitment_P(dt);
        }

        public List<HmnPublicRecruitmentCE> HmnPublicRecruitment_L(int? mrcID = null)
        {
            return _DbContext.HmnPublicRecruitment_L(mrcID);
        }
    }
}