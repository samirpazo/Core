using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnHoursWorked_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    var abp = uow.HumanResourceRepository.HmnHoursWorked_P(dt);
                    return abp;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public bool HmnHoursWorked_updateCache(int WkrID, DateTime StarTime, DateTime EndDate, int requestID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    bool rpt = uow.HumanResourceRepository.HmnHoursWorked_updateCache(WkrID, StarTime, EndDate, requestID);
                    return rpt;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTable HmnHoursWorked_L(HmnHoursWorkedFilter filter)
        {
            HmnHoursWorkedCE dta = new HmnHoursWorkedCE();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnHoursWorked_L(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public DataTable HmnHoursWorked_ListDaily(HmnHoursWorkedFilter filter)
        {
            HmnHoursWorkedCE dta = new HmnHoursWorkedCE();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnHoursWorked_ListDaily(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public DataTable HmnHoursWorked_ListMarkingWorker(HmnHoursWorkedFilter filter)
        {
            HmnHoursWorkedCE dta = new HmnHoursWorkedCE();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnHoursWorked_ListMarkingWorker(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public bool HmnHoursWorked_CreateReconsideration(HmnScheduleCacheDetailConsideration rc, int requestID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnHoursWorked_CreateReconsideration(rc, requestID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public bool HmnHoursWorked_RevertReconsideration(ReconsiderationHistory rc, int requestID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnHoursWorked_RevertReconsideration(rc, requestID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<ReconsiderationHistory> HmnHoursWorked_ReconsiderationHistory(long cacheDetailID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnHoursWorked_ReconsiderationHistory(cacheDetailID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTable HmnAttendance_GenerateDistributionReport(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnAttendance_GenerateDistributionReport(HmnHoursWorkedFilter, UsrID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTable HmnAttendance_GenerateDistributionExcel(HmnHoursWorkedFilter HmnHoursWorkedFilter, int UsrID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnAttendance_GenerateDistributionExcel(HmnHoursWorkedFilter, UsrID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTable HoursWorked_ReportExcel(HmnHoursWorkedFilter HmnHoursWorkedFilter)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HoursWorked_ReportExcel(HmnHoursWorkedFilter);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public DataTable HmnAttendance_ValidateConsolidated(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UrsID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnAttendance_ValidateConsolidated(hmnHoursWorkedFilter, UrsID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public bool HmnAttendance_SyncDay(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UrsID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnAttendance_SyncDay(hmnHoursWorkedFilter, UrsID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public DataTableAdapter HmnHoursWorked_ConsolidateReportP(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    var abp = uow.HumanResourceRepository.HmnHoursWorked_ConsolidateReportP(dt);
                    return abp;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTable HmnHoursWorked_ShowDistribution(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnHoursWorked_ShowDistribution(hmnHoursWorkedFilter, UsrID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTable HmnHoursWorked_ShowHourBankPreview(HmnHoursWorkedFilter hmnHoursWorkedFilter, int UsrID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnHoursWorked_ShowHourBankPreview(hmnHoursWorkedFilter, UsrID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public bool HmnHoursWorked_updateStatusPayd(HmnScheduleCache cache, int requestID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnHoursWorked_updateStatusPayd(cache, requestID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public bool HmnHoursWorked_ChangeStatusRest(HmnScheduleCache cache, int requestID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnHoursWorked_ChangeStatusRest(cache, requestID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
