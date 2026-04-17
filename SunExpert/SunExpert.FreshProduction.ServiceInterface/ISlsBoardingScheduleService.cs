using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        DataTableAdapter SlsBoardingSchedule_P(DataTableRequest dr);

        SlsBoardingSchedule SlsBoardingSchedule_S(SlsBoardingSchedule bos);

        SlsBoarningScheduleCE SlsBoarningScheduleSaleOrder_List(string BosOV);

    }
}
