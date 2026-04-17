using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        DataTableAdapter SlsBoardingSchedule_P(DataTableRequest dt);
        //SlsBoarningScheduleCE SlsBoarningScheduleSaleOrder_List(string SaleOrder);
        SlsBoarningScheduleCE SlsBoarningScheduleSaleOrder_List(string BosOV);

    }



}
