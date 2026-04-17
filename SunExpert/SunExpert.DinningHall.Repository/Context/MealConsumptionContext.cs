using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Repository
{
    public partial class DinningHallContext
    {
        public DataTableAdapter DghLiquidation_L(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghLiquidation_L"
               , SqlHelper.SqlParameter("Length", dt.length)
                  , SqlHelper.SqlParameter("Start", dt.start)
                     , SqlHelper.SqlParameter("Column", dt.orderColumn)
                     , SqlHelper.SqlParameter("Dir", dt.orderDir)
                     , SqlHelper.SqlParameter("Search", dt.searchText)
           );
            int total = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<LiquidationCE> rt = ObjContext.Translate<LiquidationCE>(reader).ToList();

            DataTableAdapter da = new DataTableAdapter(1, rt, total);
            return da;
        }
        public List<MealConsumptionCE> MealConsumptionbByPerson(MealConsumptionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMcsMealConsumption_ByWorkerDetail"
               , SqlHelper.SqlParameter("NtpID", obj.NtpID)
                  , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                     , SqlHelper.SqlParameter("EndDate", obj.EndDate)
           );
            List<MealConsumptionCE> rt = ObjContext.Translate<MealConsumptionCE>(reader).ToList();
            return rt;
        }
        public DataTableAdapter MealConsumption_CheckLiquidation(DataTableRequest dt, MealConsumptionCE meal)
        {
            var r = SqlHelper.ExecuteDataReader(this
                 , "DghMealConsumption_CheckLiquidation"
                 , SqlHelper.SqlParameter("Length", dt.length)
                   , SqlHelper.SqlParameter("Start", dt.start)
                   , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("BeginDate", meal.BeginDate)
                    , SqlHelper.SqlParameter("EndDate", meal.EndDate)
                    , SqlHelper.SqlParameter("TypeWorker", meal.TypeWorker)
             );
            int total = ObjContext.Translate<int>(r).FirstOrDefault();
            r.NextResult();
            DataTableAdapter dr = new DataTableAdapter(0, ObjContext.Translate<MealConsumptionCE>(r).ToList(), total);

            return dr;

        }
        public LiquidationCE MealConsumptionSetOrderSAP(MealConsumptionCE meal)
        {
            var r = SqlHelper.ExecuteDataReader(this
                , "DghLiquidation_I"
                , SqlHelper.SqlParameter("BeginDate", meal.BeginDate)
                  , SqlHelper.SqlParameter("EndDate", meal.EndDate)
                   , SqlHelper.SqlParameter("TypeWorker", meal.TypeWorker)
                    , SqlHelper.SqlParameter("LqdGlosa", meal.Period)
                        , SqlHelper.SqlParameter("LqdTotal", meal.PaymentLocal)
                        , SqlHelper.SqlParameter("LqdDiscountWorker", meal.DiscountTotal)
            );
            LiquidationCE rt = ObjContext.Translate<LiquidationCE>(r).FirstOrDefault();
            return rt;
        }

        public void MealConsumptionSetStatusLiquidacion(MealConsumptionCE meal)
        {
            SqlHelper.ExecuteSqlCommand(this
               , "DghMealConsumption_SetStatusLiquidation"
               , SqlHelper.SqlParameter("McsID", meal.McsID)
                 , SqlHelper.SqlParameter("StatusLiquidation", meal.StatusLiquidation)
           );

        }
        public MealConsumptionCE MealConsumptionConfirm(string document)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealConsumption_Confirm"
               , SqlHelper.SqlParameter("Document", document)
           );
            MealConsumptionCE rt = ObjContext.Translate<MealConsumptionCE>(reader).FirstOrDefault();
            return rt;
        }
        public MngNaturalPersonCE MngReserveGenPerson(string document)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghReserveGenPerson"
               , SqlHelper.SqlParameter("Document", document)
           );
            MngNaturalPersonCE rt = ObjContext.Translate<MngNaturalPersonCE>(reader).FirstOrDefault();
            if (rt != null)
            {
                reader.NextResult();
                rt.reserves = ObjContext.Translate<MealConsumptionCE>(reader).ToList();
            }
            return rt;
        }
        public void MngMealConsumptionMinus(MealConsumptionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealConsumptionMinus"
               , SqlHelper.SqlParameter("MltID", obj.MltID)
                , SqlHelper.SqlParameter("McsReservationDate", obj.McsReservationDate)
                  , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                  , SqlHelper.SqlParameter("All", obj.All)
                     , SqlHelper.SqlParameter("NtpID", obj.NtpID)
           );
        }
        #region Report
        public DataTableAdapter ResevesDetail(DataTableRequest dt, MealConsumptionCE obj)

        {

            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealConsumption_ByReservesDetail",
             SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                     , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                                   , SqlHelper.SqlParameter("TypeWorker", obj.TypeWorker)
                                     , SqlHelper.SqlParameter("BslID", obj.BslID)
                                       , SqlHelper.SqlParameter("CceID", obj.CceID)
                 , SqlHelper.SqlParameter("AreID", obj.AreID)
                      , SqlHelper.SqlParameter("TypeMeal", obj.MltID)
                      , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                 , SqlHelper.SqlParameter("Length", dt.length)
                 , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Search", dt.searchText)
           );
            int total = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MealConsumptionCE> rt = ObjContext.Translate<MealConsumptionCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(0, rt, total);
            return dta;
        }
        public DataTableAdapter MealConsumptionGroupByPerson(DataTableRequest dt, MealConsumptionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealConsumptionGroup_ByWorker",
             SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                     , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                                   , SqlHelper.SqlParameter("TypeWorker", obj.TypeWorker)
                 , SqlHelper.SqlParameter("AreID", obj.AreID)
                 , SqlHelper.SqlParameter("Length", dt.length)
                 , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Search", dt.searchText)
           );
            int total = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MealConsumptionCE> rt = ObjContext.Translate<MealConsumptionCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(0, rt, total);
            return dta;
        }

        public DataTableAdapter MealConsumptionGroupByPersonByPayroll(DataTableRequest dt, MealConsumptionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealConsumptionGroup_ByWorkerByPayroll",
             SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                     , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                                   , SqlHelper.SqlParameter("TypeWorker", obj.TypeWorker)
                 , SqlHelper.SqlParameter("AreID", obj.AreID)
                 , SqlHelper.SqlParameter("Length", dt.length)
                 , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Search", dt.searchText)
           );
            int total = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MealConsumptionCE> rt = ObjContext.Translate<MealConsumptionCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(0, rt, total);
            return dta;
        }
        public DataTableAdapter MealConsumptionGroupByPersonDetail(DataTableRequest dt, MealConsumptionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealConsumption_ByWorkerDetail",
                SqlHelper.SqlParameter("NtpID", obj.NtpID)
             , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                     , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                 , SqlHelper.SqlParameter("Length", dt.length)
                 , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Search", dt.searchText)
           );
            int total = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MealConsumptionCE> rt = ObjContext.Translate<MealConsumptionCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(0, rt, total);
            return dta;
        }
        public DataTableAdapter MealConsumptionPagination(DataTableRequest dt, MealConsumptionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealConsumption_P"

                 , SqlHelper.SqlParameter("Length", dt.length)
                 , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                 , SqlHelper.SqlParameter("MltID", obj.MltID)
                     , SqlHelper.SqlParameter("MndDate", obj.McsReservationDate)
                      , SqlHelper.SqlParameter("TypeAccessReserve", obj.TypeAccessReserve)
                       , SqlHelper.SqlParameter("AreID", obj.AreID)
           );
            int total = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MealConsumptionCE> rt = ObjContext.Translate<MealConsumptionCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(0, rt, total);
            return dta;
        }
        public MealConsumptionCE MealConsumptionByCostCenter(DataTableRequest dt, MealConsumptionCE obj)
        {
            MealConsumptionCE r = new MealConsumptionCE();
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealConsumption_Liquidation",
             SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                     , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                       , SqlHelper.SqlParameter("TypeWorker", obj.TypeWorker)
                 , SqlHelper.SqlParameter("Length", dt.length)
                 , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Search", dt.searchText)
           );
            int total = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            r.listForCostCenter = ObjContext.Translate<MealConsumptionCE>(reader).ToList();
            reader.NextResult();
            r.listForMeals = ObjContext.Translate<MealConsumptionCE>(reader).ToList();

            return r;
        }
        public MealConsumptionCE MealConsumption_LiquidationSAP(MealConsumptionCE obj)
        {

            MealConsumptionCE r = new MealConsumptionCE();
            if (obj.LqdID == null)
            {
                var reader = SqlHelper.ExecuteDataReader(this
                , "DghMealConsumption_LiquidationSAP"
                , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                , SqlHelper.SqlParameter("TypeWorker", obj.TypeWorker)
                );

                r.listForCostCenter = ObjContext.Translate<MealConsumptionCE>(reader).ToList();
                reader.NextResult();
                r.listForMeals = ObjContext.Translate<MealConsumptionCE>(reader).ToList(); reader.NextResult();
                r.liquidation = ObjContext.Translate<LiquidationCE>(reader).FirstOrDefault();
            }
            else
            {
                var reader = SqlHelper.ExecuteDataReader(this
                          , "DghLiquidation_S",
                        SqlHelper.SqlParameter("LqdID", obj.LqdID)

                      );

                r.listForCostCenter = ObjContext.Translate<MealConsumptionCE>(reader).ToList();
                reader.NextResult();
                r.listForMeals = ObjContext.Translate<MealConsumptionCE>(reader).ToList();
                reader.NextResult();
                r.liquidation = ObjContext.Translate<LiquidationCE>(reader).FirstOrDefault();

            }
            return r;
        }

        public int DghGetSerieSAP_OCP(string serieName)
        {
            int serie = 0;

            using (var reader = SqlHelper.ExecuteDataReader(this, "DghGetSerieSAP_OCP",
                SqlHelper.SqlParameter("SerieName", serieName)))
            {
                if (reader.Read())
                {
                    serie = reader["Series"] != DBNull.Value ? Convert.ToInt32(reader["Series"]) : 0;
                }
            }

            return serie;
        }

        public int DghGetNextNumberSAP_OCP(int serie)
        {
            int NextNumber = 0;

            using (var reader = SqlHelper.ExecuteDataReader(this, "DghGetNextNumberSAP_OCP",
                SqlHelper.SqlParameter("serie", serie)))
            {
                if (reader.Read())
                {
                    NextNumber = reader["NextNumber"] != DBNull.Value ? Convert.ToInt32(reader["NextNumber"]) : 0;
                }
            }

            return NextNumber;
        }

        public DataTable MealConsumptionByCostCenterReport(DataTableRequest dt, MealConsumptionCE obj)
        {
            DataTable rt = new DataTable();
            if (obj.LqdID == null)
            {
                var reader = SqlHelper.ExecuteDataReader(this
                   , "DghMealConsumption_LiquidationReport",
                 SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                         , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                          , SqlHelper.SqlParameter("TypeWorker", obj.TypeWorker)
               );
                rt.Load(reader);
            }
            else
            {
                var reader = SqlHelper.ExecuteDataReader(this
                      , "DghLiquidation_ByIDReport",
                    SqlHelper.SqlParameter("LqdID", obj.LqdID)
                  );
                rt.Load(reader);

            }

            return rt;
        }
        public DataTable MealConsumptionGroupByPersonReport(DataTableRequest dt, MealConsumptionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealConsumptionGroup_ByWorkerReport",
             SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                     , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                      , SqlHelper.SqlParameter("TypeWorker", obj.TypeWorker)
                 , SqlHelper.SqlParameter("AreID", obj.AreID)
                 , SqlHelper.SqlParameter("Length", dt.length)
                 , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Search", dt.searchText)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable ReservesDetailReport(DataTableRequest dt, MealConsumptionCE obj)
        {
            DataTable rt = new DataTable();
            if (obj.LqdID == null)
            {
                var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealConsumption_ByReservesDetailR",
             SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                     , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                        , SqlHelper.SqlParameter("TypeWorker", obj.TypeWorker)
                           , SqlHelper.SqlParameter("BslID", obj.BslID)
                              , SqlHelper.SqlParameter("CceID", obj.CceID)
                 , SqlHelper.SqlParameter("AreID", obj.AreID)
                 , SqlHelper.SqlParameter("Length", dt.length)
                 , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                 , SqlHelper.SqlParameter("IsLevelAdmin", dt.IsLevelAdmin)
           );
                rt.Load(reader);
            }
            else
            {
                var reader = SqlHelper.ExecuteDataReader(this
             , "DghLiquidation_ByIDDetailR",
           SqlHelper.SqlParameter("LqdID", obj.LqdID)
         );
                rt.Load(reader);
            }


            return rt;
        }
        public DataTable MealConsumptionGroupByPersonReportDetail(DataTableRequest dt, MealConsumptionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMealConsumption_ByWorkerDetailReport",
               SqlHelper.SqlParameter("NtpID", obj.NtpID),
               SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
               , SqlHelper.SqlParameter("EndDate", obj.EndDate)
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Search", dt.searchText)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public void Liquidation_Remove(LiquidationCE obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "DghLiquidation_Remove",
              SqlHelper.SqlParameter("LqdID", obj.LqdID)
            );


        }

    }
}
#endregion