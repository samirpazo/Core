using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceRepository
    {
        public DataTableAdapter HmnWeeklyProjection_P(DataTableRequest dt)
        {
            return _DbContext.HmnWeeklyProjection_P(dt);
        }

        public List<HmnWeeklyProjectionCE> HmnWeeklyProjection_L()
        {
            return _DbContext.HmnWeeklyProjection_L();
        }
    }
}