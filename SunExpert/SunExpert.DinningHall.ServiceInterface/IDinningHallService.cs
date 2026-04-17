
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.DinningHall.ServiceInterface
{
    public partial  interface IDinningHallService
    {
        void InitializeSqlDependency();


        Task MenuDailyDependency();

        #region MngMenuType
        DataTableAdapter MngMenuTypeByPagination(DataTableRequest dtr);
        List<MenuTypeCE> MngMenuTypeList();
        int MngMenuTypeSave(MenuType obj, int usr);
        #endregion

        #region MngMealType
        List<MealTypeCE> MngMealTypeList();
        DataTableAdapter MngMealTypeByPagination(DataTableRequest dtr);
        int MngMealTypeSave(MealType obj, int usr);
        DataTableAdapter MngMealTypeDetailList(MealTypeDetail dtr);
        int MngMealTypeDetailSave(MealTypeDetail obj, int usr);
        #endregion

        #region MngMeDaily
        MenuDailyCE MenuDailyByID(int MndID);
        List<MenuDailyCE> MenuDailyApproval(MenuDailyCE obj);
        DataTableAdapter DghMenuNoDailyByDate(DataTableRequest dtr, MenuDailyCE obj);
        int DghMenuDailySave(MenuDaily obj, int usr);
        int DghMenuDailyDetailSave(MenuDailyDetail obj, int usr);
        DataTableAdapter DghMenuDailyPagination(DataTableRequest dtr, MenuDailyCE obj);
        List<MenuDailyCE> MenuDailyListHigherNow();
        #endregion

        #region MngMealComsumption
        MngNaturalPersonCE MngReserveGenPerson(string document);
        int DghMealConsumptionSave(MealConsumption ob, int usr);
        void MngMealConsumptionMinus(MealConsumptionCE obj);
        MealConsumptionCE MealConsumptionConfirm(string document);
        void DghMealConsumptionSaveMassive(List<MealConsumption> obj);
        #endregion

        #region MngMealRate
        DataTableAdapter MngMealRateList(MealRate dtr);
        int MngMealRateSave(MealRate obj, int usr);
        #endregion

        #region MngMenuWorker
        DataTable MenuTypeWorkerReport(DataTableRequest dtr);
        DataTableAdapter MenuTypeWorkerPagination(DataTableRequest dtr);
        int MenuTypeWorkerSave(MenuTypeWorker obj, int usr);
        DataTableAdapter MenuTypeWorkerUnassignedPagination(DataTableRequest dtr);
        List<MngWorkerCE> HmnWorkerCE_L(MngWorkerCE filter);
        #endregion     

        List<MealConsumptionCE> MealConsumptionbByPerson(MealConsumptionCE obj);
        DataTableAdapter MealConsumptionGroupByPersonByPayroll(DataTableRequest dt, MealConsumptionCE obj);
        DataTableAdapter MealConsumptionGroupByPerson(DataTableRequest dt, MealConsumptionCE obj);
        DataTableAdapter MealConsumptionGroupByPersonDetail(DataTableRequest dt, MealConsumptionCE obj);
        DataTableAdapter MealConsumptionPagination(DataTableRequest dt, MealConsumptionCE obj);
        bool loadSAP(MealConsumptionCE obj, SecUserSAPCE userSAP,
            string ComedorCardCodeSAP, string ComedorCardNameSAP, int ComedorContactPersonCodSAP
            , string period, string ctaEmpleados, string ctaObreros);

        Task<bool> LoadSAPDEMOAsync(MealConsumptionCE obj, SecUserSAPCE userSAP,
           string ComedorCardCodeSAP, string ComedorCardNameSAP, int ComedorContactPersonCodSAP
           , string period, string ctaEmpleados, string ctaObreros);
        DataTableAdapter ResevesDetail(DataTableRequest dt, MealConsumptionCE obj);
        DataTable ReservesDetailReport(DataTableRequest dt, MealConsumptionCE obj);
        #region Report

        DataTable MealConsumptionGroupByPersonReport(DataTableRequest dt, MealConsumptionCE obj);
        DataTable MealConsumptionGroupByPersonReportDetail(DataTableRequest dt, MealConsumptionCE obj);
        MealConsumptionCE MealConsumptionByCostCenter(DataTableRequest dt, MealConsumptionCE obj);
        DataTable MealConsumptionByCostCenterReport(DataTableRequest dt, MealConsumptionCE obj);
        MealConsumptionCE MealConsumption_LiquidationSAP(MealConsumptionCE obj);
        DataTableAdapter MealConsumption_CheckLiquidation(DataTableRequest dt, MealConsumptionCE meal);
        DataTable DghMenuDailyReport(MenuDailyCE obj);

        #endregion

        #region LIQUIDATION
        void Liquidation_Remove(LiquidationCE dt);
        DataTableAdapter DghLiquidation_L(DataTableRequest dt);
        void MealConsumptionSetStatusLiquidacion(MealConsumptionCE meal);
        #endregion

        #region Reservacion de nuevo personal
        List<DghReservationNewPerson> DghReservationNewPerson_L();
        DataTableAdapter DghReservationNewPerson_P(DataTableRequest dtr);
        DghReservationNewPerson DghReservationNewPerson_S(DghReservationNewPerson obj);
        #endregion

        DataTableAdapter DghBalanceDinningRoom_P(DataTableRequest dtr);

        DhgMenuReview DhgMenuReview_Save(DhgMenuReview obj);
    }
}
