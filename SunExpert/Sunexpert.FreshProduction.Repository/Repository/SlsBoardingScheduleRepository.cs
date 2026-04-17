using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter SlsBoardingSchedule_P(DataTableRequest dt)
        {
            return _DbContext.SlsBoardingSchedule_P(dt);
        }
        //public List<SlsBoarningScheduleCE> SlsBoarningScheduleSaleOrder_List(string BosOV)
        //{
        //    return _DbContext.SlsBoarningScheduleSaleOrder_List(BosOV);
        //}
        public SlsBoarningScheduleCE SlsBoarningScheduleSaleOrder_List(string BosOV)
        {
            return _DbContext.SlsBoarningScheduleSaleOrder_List(BosOV);
        }

    }
}
