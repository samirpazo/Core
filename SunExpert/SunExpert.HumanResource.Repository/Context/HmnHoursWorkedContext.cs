using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{

    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnHoursWorked_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnHoursWorkedFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnHoursWorked_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
                    , SqlHelper.SqlParameter("WkrID", filter.WkrID ?? 0)
                   , SqlHelper.SqlParameter("InitDate", filter.InitDate)
                   , SqlHelper.SqlParameter("EndDate", filter.EndDate)
                   , SqlHelper.SqlParameter("AreID", filter.AreID)
                   , SqlHelper.SqlParameter("CmpID", filter.CmpID)
                   , SqlHelper.SqlParameter("TypePayroll", filter.TypePayroll ?? 0)
                   , SqlHelper.SqlParameter("TypeTurn", filter.TypeTurn ?? 0)
                   , SqlHelper.SqlParameter("SearchInconsistence", filter.SearchInconsistence)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnScheduleCacheCE> list = ObjContext.Translate<HmnScheduleCacheCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
        public DataTable HmnHoursWorked_L(HmnHoursWorkedFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnAttendance_Report"
                     , SqlHelper.SqlParameter("InitDate", filter.InitDate)
                    , SqlHelper.SqlParameter("EndDate", filter.EndDate)
                    , SqlHelper.SqlParameter("WkrID", filter.WkrID)
                    , SqlHelper.SqlParameter("CmpID", filter.CmpID)
                    , SqlHelper.SqlParameter("TypePayrolls", filter.TypePayrolls == "0" ? "" : filter.TypePayrolls)
                    , SqlHelper.SqlParameter("AreIDs", filter.AreIDs ?? "")
                    //, SqlHelper.SqlParameter("TypePayroll", filter.TypePayroll)
                    //, SqlHelper.SqlParameter("AreID", filter.AreID)
                    , SqlHelper.SqlParameter("TypeTurn", filter.TypeTurn)
                    , SqlHelper.SqlParameter("TypeReport", filter.TypeReport)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable HmnHoursWorked_ListDaily(HmnHoursWorkedFilter filter)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnAttendance_ReportWorkingHourDaily",
                    SqlHelper.SqlParameter("InitDate", filter.InitDate),
                    SqlHelper.SqlParameter("EndDate", filter.EndDate),
                    SqlHelper.SqlParameter("WkrID", filter.WkrID),
                    SqlHelper.SqlParameter("CmpID", filter.CmpID),
                    SqlHelper.SqlParameter("TypePayrolls", filter.TypePayrolls == "0" ? "" : filter.TypePayrolls),
                    SqlHelper.SqlParameter("AreIDs", filter.AreIDs ?? ""),
                    SqlHelper.SqlParameter("CrdID", filter.CrdID),
                    SqlHelper.SqlParameter("TypeTurn", filter.TypeTurn),
                    SqlHelper.SqlParameter("QtyHours", filter.QtyHours)
                );

                DataTable rt = new DataTable();
                rt.Load(reader);
                return rt;
            }
            catch (SqlException ex)
            {
                // Esto te dará el mensaje real de SQL
                throw new Exception($"Error en SP: {ex.Message}", ex);
            }
        }
        public DataTable HmnHoursWorked_ListMarkingWorker(HmnHoursWorkedFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnMarking_Worker"
                     , SqlHelper.SqlParameter("InitDate", filter.InitDate)
                    , SqlHelper.SqlParameter("WkrID", filter.WkrID)
                    , SqlHelper.SqlParameter("CmpID", filter.CmpID)
                    , SqlHelper.SqlParameter("TypePayroll", filter.TypePayroll)
                    , SqlHelper.SqlParameter("AreID", filter.AreID)
                    , SqlHelper.SqlParameter("CrdID", filter.CrdID)
                    , SqlHelper.SqlParameter("TypeTurn", filter.TypeTurn)
                    , SqlHelper.SqlParameter("MrkIncidence", filter.MrkIncidence)
                    , SqlHelper.SqlParameter("InitTime", filter.InitTime)
                    , SqlHelper.SqlParameter("EndTime", filter.EndTime)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public bool HmnHoursWorked_updateCache(int WkrID, DateTime StarDate, DateTime EndDate, int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnHoursWorked_updateCache"
                    , SqlHelper.SqlParameter("WkrID", WkrID)
                   , SqlHelper.SqlParameter("DateFrom", StarDate)
                   , SqlHelper.SqlParameter("DateTo", EndDate)
                   , SqlHelper.SqlParameter("UsrID", requestID)

            );
            return true;

        }
        public bool HmnHoursWorked_CreateReconsideration(HmnScheduleCacheDetailConsideration rc, int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnHoursWorked_CreateReconsideration"
                    , SqlHelper.SqlParameter("CacheDetailID", rc.CacheDetailID)
                    , SqlHelper.SqlParameter("MrkScheduleDate", rc.MarkingDate)
                    , SqlHelper.SqlParameter("MrkOldBeginDateTime", rc.PrevEntryTime)
                    , SqlHelper.SqlParameter("MrkOldEndDateTime", rc.PrevExitTime)
                    , SqlHelper.SqlParameter("MrkNewBeginDateTime", rc.NewEntryTime)
                    , SqlHelper.SqlParameter("MrkNewEndDateTime", rc.NewExitTime)
                   , SqlHelper.SqlParameter("MrkObservation", rc.Observation)
                   , SqlHelper.SqlParameter("AttachmentPath", rc.AttachmentPath)
                   , SqlHelper.SqlParameter("MrkRequestedBy", requestID)
            );
            bool rpt = true;
            return rpt;
        }
        public bool HmnHoursWorked_RevertReconsideration(ReconsiderationHistory rc, int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnHoursWorked_RevertReconsideration"
                    , SqlHelper.SqlParameter("ReconsiderationID", rc.ReconsiderationID)
                   , SqlHelper.SqlParameter("RequestedBy", requestID)
            );
            bool rpt = true;
            return rpt;
        }
        public List<ReconsiderationHistory> HmnHoursWorked_ReconsiderationHistory(long cacheDetailID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnHoursWorked_ReconsiderationHistory"
                    , SqlHelper.SqlParameter("CacheDetailID", cacheDetailID)
            );
            List<ReconsiderationHistory> list = ObjContext.Translate<ReconsiderationHistory>(reader).ToList();
            return list;

        }

        public DataTable HmnAttendance_GenerateDistributionReport(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnAttendance_GenerateDistributionReport"
                    , SqlHelper.SqlParameter("WkrID", HmnHoursWorkedFilter.WkrID ?? 0)
                    , SqlHelper.SqlParameter("AreID", HmnHoursWorkedFilter.AreID ?? 0)
                   , SqlHelper.SqlParameter("InitDate", HmnHoursWorkedFilter.InitDate)
                   , SqlHelper.SqlParameter("EndDate", HmnHoursWorkedFilter.EndDate)
                   , SqlHelper.SqlParameter("Compensation", HmnHoursWorkedFilter.Compensation)
                   , SqlHelper.SqlParameter("UserID", UsrID)
            );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable HmnAttendance_GenerateDistributionExcel(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnAttendance_GenerateDistributionExcel"
                    , SqlHelper.SqlParameter("WkrID", HmnHoursWorkedFilter.WkrID ?? 0)
                   , SqlHelper.SqlParameter("InitDate", HmnHoursWorkedFilter.InitDate)
                   , SqlHelper.SqlParameter("EndDate", HmnHoursWorkedFilter.EndDate)
                   , SqlHelper.SqlParameter("AreID", HmnHoursWorkedFilter.AreID)
                   , SqlHelper.SqlParameter("CmpID", HmnHoursWorkedFilter.CmpID)
                   , SqlHelper.SqlParameter("TypePayroll", HmnHoursWorkedFilter.TypePayroll ?? 0)
                   , SqlHelper.SqlParameter("TypeTurn", HmnHoursWorkedFilter.TypeTurn ?? 0)
                , SqlHelper.SqlParameter("Validate", HmnHoursWorkedFilter.Validate)
            );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable HoursWorked_ReportExcel(HmnHoursWorkedFilter HmnHoursWorkedFilter)
        {
            try
            {
                var reader = SqlHelper.ExecuteDataReader(
                        this,
                        "HoursWorked_ReportExcel"
                        , SqlHelper.SqlParameter("WkrID", HmnHoursWorkedFilter.WkrID ?? 0)
                       , SqlHelper.SqlParameter("InitDate", HmnHoursWorkedFilter.InitDate)
                       , SqlHelper.SqlParameter("EndDate", HmnHoursWorkedFilter.EndDate)
                       , SqlHelper.SqlParameter("AreID", HmnHoursWorkedFilter.AreID)
                       , SqlHelper.SqlParameter("CmpID", HmnHoursWorkedFilter.CmpID)
                       , SqlHelper.SqlParameter("TypePayroll", HmnHoursWorkedFilter.TypePayroll ?? 0)
                       , SqlHelper.SqlParameter("TypeTurn", HmnHoursWorkedFilter.TypeTurn ?? 0)
                    , SqlHelper.SqlParameter("Validate", HmnHoursWorkedFilter.Validate)
                );
                DataTable rt = new DataTable();
                rt.Load(reader);
                return rt;
            }
            catch (SqlException ex)
            {
                // Esto te dará el mensaje real de SQL
                throw new Exception($"Error en SP: {ex.Message}", ex);
            }
        }
        public DataTable HmnAttendance_ValidateConsolidated(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "HmnAttendance_ValidateConsolidated"
                , SqlHelper.SqlParameter("WkrID", hmnHoursWorkedFilter.WkrID ?? 0)
                    , SqlHelper.SqlParameter("AreID", hmnHoursWorkedFilter.AreID ?? 0)
                   , SqlHelper.SqlParameter("InitDate", hmnHoursWorkedFilter.InitDate)
                   , SqlHelper.SqlParameter("EndDate", hmnHoursWorkedFilter.EndDate)
                   //, SqlHelper.SqlParameter("Compensation", hmnHoursWorkedFilter.Compensation)
                   , SqlHelper.SqlParameter("UserID", UsrID)
                );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public bool HmnAttendance_SyncDay(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "HmnCache_SyncDay"
                , SqlHelper.SqlParameter("WkrID", hmnHoursWorkedFilter.WkrID)
                    , SqlHelper.SqlParameter("TargetDate", hmnHoursWorkedFilter.InitDate)
                   , SqlHelper.SqlParameter("UsrID", UsrID)
                );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return true;
        }

        public DataTableAdapter HmnHoursWorked_ConsolidateReportP(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnHoursWorkedFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnHoursWorked_ConsolidateReportP",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
                    , SqlHelper.SqlParameter("WkrID", filter.WkrID ?? 0)
                   , SqlHelper.SqlParameter("InitDate", filter.InitDate)
                   , SqlHelper.SqlParameter("EndDate", filter.EndDate)
                   , SqlHelper.SqlParameter("AreID", filter.AreID)
                   , SqlHelper.SqlParameter("CmpID", filter.CmpID)
                   , SqlHelper.SqlParameter("TypePayroll", filter.TypePayroll ?? 0)
                   , SqlHelper.SqlParameter("TypeTurn", filter.TypeTurn ?? 0)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnScheduleCacheCE> list = ObjContext.Translate<HmnScheduleCacheCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public DataTable HmnHoursWorked_ShowDistribution(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnHoursWorked_ShowDistribution"
                    , SqlHelper.SqlParameter("WkrID", HmnHoursWorkedFilter.WkrID ?? 0)
                    , SqlHelper.SqlParameter("AreID", HmnHoursWorkedFilter.AreID ?? 0)
                   , SqlHelper.SqlParameter("InitDate", HmnHoursWorkedFilter.InitDate)
                   , SqlHelper.SqlParameter("EndDate", HmnHoursWorkedFilter.EndDate)
                   , SqlHelper.SqlParameter("Compensation", HmnHoursWorkedFilter.Compensation)
                   , SqlHelper.SqlParameter("UserID", UsrID)
            );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable HmnHoursWorked_ShowHourBankPreview(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnHoursWorked_ShowHourBankPreview"
                    , SqlHelper.SqlParameter("WkrID", HmnHoursWorkedFilter.WkrID ?? 0)
                   //, SqlHelper.SqlParameter("AreID", HmnHoursWorkedFilter.AreID ?? 0)
                   , SqlHelper.SqlParameter("InitDate", HmnHoursWorkedFilter.InitDate)
                   , SqlHelper.SqlParameter("EndDate", HmnHoursWorkedFilter.EndDate)
                   , SqlHelper.SqlParameter("UserID", UsrID)
            );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public bool HmnHoursWorked_updateStatusPayd(HmnScheduleCache cache, int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnHoursWorked_updateStatusPayd"
                    , SqlHelper.SqlParameter("CacheID", cache.CacheID)
                   , SqlHelper.SqlParameter("UsrID", requestID)
            );
            return true;
        }

        public bool HmnHoursWorked_ChangeStatusRest(HmnScheduleCache cache, int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnHoursWorked_ChangeStatusRest"
                    , SqlHelper.SqlParameter("CacheID", cache.CacheID)
                   , SqlHelper.SqlParameter("UsrID", requestID)
            );
            return true;
        }
    }
}
