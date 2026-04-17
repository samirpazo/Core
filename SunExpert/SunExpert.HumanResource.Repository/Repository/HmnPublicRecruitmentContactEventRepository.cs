using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceRepository
    {
        public DataTableAdapter HmnPublicRecruitmentContactEvent_P(DataTableRequest dt)
        {
            return _DbContext.HmnPublicRecruitmentContactEvent_P(dt);
        }

        public List<HmnPublicRecruitmentContactEventCE> HmnPublicRecruitmentContactEvent_L()
        {
            return _DbContext.HmnPublicRecruitmentContactEvent_L();
        }
    }
}