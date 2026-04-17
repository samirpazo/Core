using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SunExpert.DinningHall.RepositoryInterface.Repository
{
    public partial interface IDinningHallRepository : IRepositoryDev
    {
        Task MenuDailyDependency();
        #region MenuType
        DataTableAdapter MngMenuTypePagination(DataTableRequest dtr);
        DataTableAdapter MngMealTypePagination(DataTableRequest dtr);
        #endregion
        DataTableAdapter MngMealRateList(MealRate dtr);
        DataTableAdapter MngMealTypeDetailList(MealTypeDetail dtr);
        List<MenuTypeCE> MngMenuTypeList();
        DataTableAdapter DghMenuNoDailyByDate(DataTableRequest dtr, MenuDailyCE obj);
        DataTableAdapter DghMenuDailyPagination(DataTableRequest dtr, MenuDailyCE obj);
        List<MenuDailyCE> MenuDailyListHigherNow();
        List<MenuDailyCE> MenuDailyApproval(MenuDailyCE obj);
        MenuDailyCE MenuDailyByID(int MndID);
        DataTableAdapter MenuTypeWorkerPagination(DataTableRequest dtr);
        DataTableAdapter MenuTypeWorkerUnassignedPagination(DataTableRequest dtr);
        List<MngWorkerCE> HmnWorkerCE_L(MngWorkerCE filter);
        List<MealTypeCE> MngMealTypeList();
        MngNaturalPersonCE MngReserveGenPerson(string document);

        void MngMealConsumptionMinus(MealConsumptionCE obj);
        MealConsumptionCE MealConsumptionConfirm(string document);

        #region liquidation
        void Liquidation_Remove(LiquidationCE obj);
        DataTableAdapter DghLiquidation_L(DataTableRequest dt);

        DataTableAdapter MealConsumptionGroupByPersonByPayroll(DataTableRequest dt, MealConsumptionCE obj);
        DataTableAdapter MealConsumptionGroupByPerson(DataTableRequest dt, MealConsumptionCE obj);
        DataTableAdapter MealConsumptionGroupByPersonDetail(DataTableRequest dt, MealConsumptionCE obj);
        MealConsumptionCE MealConsumptionByCostCenter(DataTableRequest dt, MealConsumptionCE mc);
        LiquidationCE MealConsumptionSetOrderSAP(MealConsumptionCE meal);
        void MealConsumptionSetStatusLiquidacion(MealConsumptionCE meal);
        List<MealConsumptionCE> MealConsumptionbByPerson(MealConsumptionCE obj);
        DataTableAdapter MealConsumptionPagination(DataTableRequest dt, MealConsumptionCE obj);
        #endregion

        #region Report
        DataTable MenuTypeWorkerReport(DataTableRequest dtr);
        DataTable DghMenuDailyReport(MenuDailyCE obj);
        DataTable MealConsumptionGroupByPersonReport(DataTableRequest dt, MealConsumptionCE obj);
        DataTable MealConsumptionGroupByPersonReportDetail(DataTableRequest dt, MealConsumptionCE obj);
        DataTable MealConsumptionByCostCenterReport(DataTableRequest dt, MealConsumptionCE mc);
        MealConsumptionCE MealConsumption_LiquidationSAP(MealConsumptionCE obj);
        int DghGetSerieSAP_OCP(string serieName);
        int DghGetNextNumberSAP_OCP(int serie);
        DataTableAdapter MealConsumption_CheckLiquidation(DataTableRequest dt, MealConsumptionCE meal);
        DataTableAdapter ResevesDetail(DataTableRequest dt, MealConsumptionCE obj);
        DataTable ReservesDetailReport(DataTableRequest dt, MealConsumptionCE obj);
        #endregion

        #region Reservacion de nuevo personal
        List<DghReservationNewPerson> DghReservationNewPerson_L();
        DataTableAdapter DghReservationNewPerson_P(DataTableRequest dtr);
        #endregion
        DataTableAdapter DghBalanceDinningRoom_P(DataTableRequest dtr);
    }
}
