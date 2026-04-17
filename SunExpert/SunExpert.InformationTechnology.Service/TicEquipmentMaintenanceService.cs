using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {
        public DataTableAdapter TicEquipmentMaintenance_P(DataTableRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentMaintenance_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }


        public DataTableAdapter TicEquipmentMaintenanceDetail_P(DataTableRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentMaintenanceDetail_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }



        public List<TicEquipmentMaintenanceListCE> TicEquipmentMaintenance_L(TicEquipmentMaintenanceListFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentMaintenance_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        public TicEquipmentMaintenanceGroup TicEquipmentMaintenance_I(TicEquipmentMaintenanceGroup group)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    //// Groups
                    //if (group.EmgID != 0)
                    //{
                    //    uow.InformationTechnologyRepository.Attach<TicEquipmentMaintenanceGroup>(group);
                    //}
                    //else
                    //{
                    //    uow.InformationTechnologyRepository.Add<TicEquipmentMaintenanceGroup>(group);
                    //}

                    //uow.SaveChangesTransaction();


                    // 🔹 GROUP
                    if (group.EmgID != 0)
                    {


                        foreach (var maintenance in group.TicEquipmentMaintenances)
                        {
                            if (maintenance.TemID != 0)
                                uow.InformationTechnologyRepository.Attach<TicEquipmentMaintenance>(maintenance);
                            else
                                uow.InformationTechnologyRepository.Add<TicEquipmentMaintenance>(maintenance);

                            // 🔹 DETAILS

                            foreach (var detail in maintenance.TicEquipmentMaintenanceDetails)
                            {
                                if (detail.EmdID != 0)
                                    uow.InformationTechnologyRepository.Attach<TicEquipmentMaintenanceDetail>(detail);
                                else
                                    uow.InformationTechnologyRepository.Add<TicEquipmentMaintenanceDetail>(detail);
                            }

                        }

                        uow.InformationTechnologyRepository.Attach<TicEquipmentMaintenanceGroup>(group);

                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicEquipmentMaintenanceGroup>(group);
                    }

                    // 🔹 MAINTENANCES
                                
                    uow.SaveChangesTransaction();


                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return group;
            }
        }
        public List<TicEquipmentMaintenanceByIdCE> TicEquipmentMaintenance_GetMaintenanceByID(int TemID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentMaintenance_GetMaintenanceByID(TemID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public bool TicEquipmentMaintenance_D(int TemID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    bool rpt = uow.InformationTechnologyRepository.TicEquipmentMaintenance_D(TemID);
                    return rpt;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<TicEquipmentMaintenanceGroupDetailCE> TicEquipmentMaintenanceGroup_Detail(int EmgID)
        {
            List<TicEquipmentMaintenanceGroupDetailCE> dta = new List<TicEquipmentMaintenanceGroupDetailCE>();
            using (IInformationTechnologyUoW ouw = GetUoWInstance())
            {
                dta = ouw.InformationTechnologyRepository.TicEquipmentMaintenanceGroup_Detail(EmgID);
            }
            return dta;
        }

        public List<TicEquipmentMaintenanceDetailReprograListCE> TicEquipmentMaintenanceDetailReprogram_List(int EmgID)
        {
            List<TicEquipmentMaintenanceDetailReprograListCE> dta = new List<TicEquipmentMaintenanceDetailReprograListCE>();
            using (IInformationTechnologyUoW ouw = GetUoWInstance())
            {
                dta = ouw.InformationTechnologyRepository.TicEquipmentMaintenanceDetailReprogram_List(EmgID);
            }
            return dta;
        }
        
    }
}
