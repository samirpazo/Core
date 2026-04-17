using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Request;
using System;
using System.Collections.Generic;
using System.Data;
namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnHoursWorked_P(DataTableRequest dt);
        bool HmnHoursWorked_updateCache(int SdwID, DateTime InitDate, DateTime EndDate, int requestID);
        DataTable HmnHoursWorked_L(HmnHoursWorkedFilter filter);
        DataTable HmnHoursWorked_ListDaily(HmnHoursWorkedFilter filter);
        DataTable HmnHoursWorked_ListMarkingWorker(HmnHoursWorkedFilter filter);
        bool HmnHoursWorked_CreateReconsideration(HmnScheduleCacheDetailConsideration rc, int requestID);
        bool HmnHoursWorked_RevertReconsideration(ReconsiderationHistory rc, int requestID);
        List<ReconsiderationHistory> HmnHoursWorked_ReconsiderationHistory(long cacheDetailID);
        DataTable HmnAttendance_GenerateDistributionReport(HmnHoursWorkedFilter HmnHoursWorkedFilter,int UsrID);
        DataTable HmnAttendance_GenerateDistributionExcel(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID);
        DataTable HoursWorked_ReportExcel(HmnHoursWorkedFilter HmnHoursWorkedFilter);
        DataTable HmnAttendance_ValidateConsolidated(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID);
        bool HmnAttendance_SyncDay(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID);
        DataTableAdapter HmnHoursWorked_ConsolidateReportP(DataTableRequest dt);
        DataTable HmnHoursWorked_ShowDistribution(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID);
        DataTable HmnHoursWorked_ShowHourBankPreview(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID);
        bool HmnHoursWorked_updateStatusPayd(HmnScheduleCache cache, int requestID);
        bool HmnHoursWorked_ChangeStatusRest(HmnScheduleCache cache, int requestID);

    }
}
