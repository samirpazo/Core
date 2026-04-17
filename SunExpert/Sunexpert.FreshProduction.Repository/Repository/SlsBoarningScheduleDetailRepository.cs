using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter SlsBoarningScheduleDetail_P(DataTableRequest dt)
        {
            return _DbContext.SlsBoarningScheduleDetail_P(dt);
        }

        public List<SlsBoarningScheduleDetailCE> SlsBoarningScheduleDetail_List(int BosID)
        {
            return _DbContext.SlsBoarningScheduleDetail_List(BosID);
        }

    }
}
