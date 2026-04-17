using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {
        public DataTableAdapter TicEquipmentMaintenanceTasks_P(DataTableRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentMaintenanceTasks_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public bool TicEquipmentMaintenanceTasks_UpdateStatus(TicEquipmentMaintenanceChangeStatus obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    bool rpt = uow.InformationTechnologyRepository.TicEquipmentMaintenanceTasks_UpdateStatus(obj);
                    return rpt;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public TicEquipmentMaintenanceReport TicEquipmentMaintenanceReport_I(TicEquipmentMaintenanceReport report)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {

                try
                {
                    // Groups
                    if (report.RptID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicEquipmentMaintenanceReport>(report);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicEquipmentMaintenanceReport>(report);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return report;

            }
        }
        public TicEquipmentMaintenanceDetailReprogram TicEquipmentMaintenanceDetailReprogram_I(TicEquipmentMaintenanceDetailReprogram reprogram)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (reprogram.MdrID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicEquipmentMaintenanceDetailReprogram>(reprogram);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicEquipmentMaintenanceDetailReprogram>(reprogram);
                    }

                    uow.SaveChangesTransaction();
                    return reprogram;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        public TicEquipmentMaintenanceReportByIdCE TicEquipmentMaintenance_GetReportByID(int EmdID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentMaintenance_GetReportByID(EmdID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public List<TicEquipmentMaintenanceReprogramByIdCE> TicEquipmentMaintenance_GetReprogramByID(int EmdID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentMaintenance_GetReprogramByID(EmdID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public TicEquipmentMaintenanceDetailReportCE TicEquipmentMaintenanceDetail_Report(int EmdID)
        {
            TicEquipmentMaintenanceDetailReportCE dta = new TicEquipmentMaintenanceDetailReportCE();
            using (IInformationTechnologyUoW ouw = GetUoWInstance())
            {
                dta = ouw.InformationTechnologyRepository.TicEquipmentMaintenanceDetail_Report(EmdID);
            }
            return dta;
        }



    }
}
