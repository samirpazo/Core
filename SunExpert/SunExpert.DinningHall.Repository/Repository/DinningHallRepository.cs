
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.RepositoryInterface.Repository;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Repository
{
    public partial class DinningHallRepository : RepositoryDev, IDinningHallRepository
    {
        #region Variables
        protected DinningHallContext _DbContext;
        #endregion


        #region Constructor
        public DinningHallRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (DinningHallContext)context;
        }

        #endregion

        #region MngDinningHall
        public DataTableAdapter MngMenuTypePagination(DataTableRequest dtr)
        {
            return _DbContext.MngMenuTypeByPagination(dtr);
        }
        public List<MenuTypeCE> MngMenuTypeList()
        {
            return _DbContext.MngMenuTypeList();
        }
        public DataTableAdapter MngMealTypePagination(DataTableRequest dtr)
        {
            return _DbContext.MngMealTypeByPagination(dtr);
        }
        public DataTableAdapter MngMealRateList(MealRate dtr)
        {
            return _DbContext.MngMealRateList(dtr);
        }
        public DataTableAdapter MngMealTypeDetailList(MealTypeDetail dtr)
        {
            return _DbContext.MngMealTypeDetailList(dtr);
        }
        public DataTableAdapter DghMenuDailyPagination(DataTableRequest dtr, MenuDailyCE obj)
        {
            return _DbContext.DghMenuDailyPagination(dtr, obj);
        }

        public List<MenuDailyCE> MenuDailyApproval(MenuDailyCE obj)
        {
            return _DbContext.MenuDailyApproval(obj);
        }
        public DataTableAdapter DghMenuNoDailyByDate(DataTableRequest dtr, MenuDailyCE obj)
        {
            return _DbContext.DghMenuNoDailyByDate(dtr, obj);
        }
        public List<MenuDailyCE> MenuDailyListHigherNow()
        {
            return _DbContext.MenuDailyListHigherNow();
        }
        public MenuDailyCE MenuDailyByID(int MndID)
        {
            return _DbContext.MenuDailyByID(MndID);
        }
        public DataTable MenuTypeWorkerReport(DataTableRequest dtr)
        {
            return _DbContext.MenuTypeWorkerReport(dtr);
        }
        public DataTableAdapter MenuTypeWorkerPagination(DataTableRequest dtr)
        {
            return _DbContext.MenuTypeWorkerPagination(dtr);
        }
        public DataTableAdapter MenuTypeWorkerUnassignedPagination(DataTableRequest dtr)
        {
            return _DbContext.MenuTypeWorkerUnassignedPagination(dtr);
        }
        public List<MngWorkerCE> HmnWorkerCE_L(MngWorkerCE filter)
        {
            return _DbContext.HmnWorkerCE_L(filter);
        }
        public List<MealTypeCE> MngMealTypeList()
        {
            return _DbContext.MngMealTypeList();
        }
        public MngNaturalPersonCE MngReserveGenPerson(string document)
        {
            return _DbContext.MngReserveGenPerson(document);
        }
        public void MngMealConsumptionMinus(MealConsumptionCE obj)
        {
            _DbContext.MngMealConsumptionMinus(obj);
        }
        public MealConsumptionCE MealConsumptionConfirm(string document)
        {
            return _DbContext.MealConsumptionConfirm(document);
        }

        public List<MealConsumptionCE> MealConsumptionbByPerson(MealConsumptionCE m)
        {
            return _DbContext.MealConsumptionbByPerson(m);
        }
        public DataTableAdapter MealConsumptionGroupByPerson(DataTableRequest dt, MealConsumptionCE m)
        {
            return _DbContext.MealConsumptionGroupByPerson(dt, m);
        }
        public DataTableAdapter MealConsumptionGroupByPersonByPayroll(DataTableRequest dt, MealConsumptionCE m)
        {
            return _DbContext.MealConsumptionGroupByPersonByPayroll(dt, m);
        }
        public DataTableAdapter MealConsumptionPagination(DataTableRequest dt, MealConsumptionCE m)
        {
            return _DbContext.MealConsumptionPagination(dt, m);
        }
        public DataTableAdapter MealConsumptionGroupByPersonDetail(DataTableRequest dt, MealConsumptionCE m)
        {
            return _DbContext.MealConsumptionGroupByPersonDetail(dt, m);
        }
        public MealConsumptionCE MealConsumptionByCostCenter(DataTableRequest dt, MealConsumptionCE mc)
        {
            return _DbContext.MealConsumptionByCostCenter(dt, mc);
        }
        public MealConsumptionCE MealConsumption_LiquidationSAP(MealConsumptionCE mc)
        {
            return _DbContext.MealConsumption_LiquidationSAP(mc);
        }

        public int DghGetSerieSAP_OCP(string serieName)
        {
            return _DbContext.DghGetSerieSAP_OCP(serieName);
        }
        public int DghGetNextNumberSAP_OCP(int serie)
        {
            return _DbContext.DghGetNextNumberSAP_OCP(serie);
        }

        public LiquidationCE MealConsumptionSetOrderSAP(MealConsumptionCE meal)
        {
            return _DbContext.MealConsumptionSetOrderSAP(meal);
        }
        public DataTableAdapter ResevesDetail(DataTableRequest dt, MealConsumptionCE mc)
        {
            return _DbContext.ResevesDetail(dt, mc);
        }

        public async Task MenuDailyDependency()
        {
            await _DbContext.MenuDailyDependency();
        }

        #endregion

        #region Report
        public DataTable MealConsumptionGroupByPersonReport(DataTableRequest dt, MealConsumptionCE m)
        {
            return _DbContext.MealConsumptionGroupByPersonReport(dt, m);
        }
        public DataTableAdapter MealConsumption_CheckLiquidation(DataTableRequest dt, MealConsumptionCE meal)
        {
            return _DbContext.MealConsumption_CheckLiquidation(dt, meal);
        }
        public DataTable DghMenuDailyReport(MenuDailyCE m)
        {
            return _DbContext.DghMenuDailyReport(m);
        }
        public DataTable MealConsumptionGroupByPersonReportDetail(DataTableRequest dt, MealConsumptionCE m)
        {
            return _DbContext.MealConsumptionGroupByPersonReportDetail(dt, m);
        }
        public DataTable MealConsumptionByCostCenterReport(DataTableRequest dt, MealConsumptionCE mc)
        {
            return _DbContext.MealConsumptionByCostCenterReport(dt, mc);
        }
        public DataTable ReservesDetailReport(DataTableRequest dt, MealConsumptionCE mc)
        {
            return _DbContext.ReservesDetailReport(dt, mc);
        }
        public void MealConsumptionSetStatusLiquidacion(MealConsumptionCE meal)
        {
            _DbContext.MealConsumptionSetStatusLiquidacion(meal);
        }
        public DataTableAdapter DghLiquidation_L(DataTableRequest dt)
        {
            return _DbContext.DghLiquidation_L(dt);
        }
        public void Liquidation_Remove(LiquidationCE dt)
        {
            _DbContext.Liquidation_Remove(dt);
        }
        #endregion

        #region Reservacion de nuevo personal
        public List<DghReservationNewPerson> DghReservationNewPerson_L()
        {
            return _DbContext.DghReservationNewPerson_L();
        }
        public DataTableAdapter DghReservationNewPerson_P(DataTableRequest dtr)
        {
            return _DbContext.DghReservationNewPerson_P(dtr);
        }
        #endregion

        public DataTableAdapter DghBalanceDinningRoom_P(DataTableRequest dtr)
        {
            return _DbContext.DghBalanceDinningRoom_P(dtr);
        }
    }
}
