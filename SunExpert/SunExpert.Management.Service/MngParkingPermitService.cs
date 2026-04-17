using System;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        public DataTableAdapter MngParkingPermitPagination(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ManagementRepository.MngParkingPermitPagination(dr);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public MngParkingPermitCE ValidateAccess(MngParkingPermitCE dt)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.ManagementRepository.ValidateAccess(dt);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return dt;
        }

        public MngParkingPermit MngParkingPermit_Save(MngParkingPermit obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PkpID != 0)
                    {
                        if (obj.ListVehicle != null)
                        {
                            uow.ManagementRepository.Attach<MngParkingPermitVehicles>(obj.ListVehicle);
                        }
                        uow.ManagementRepository.Attach<MngParkingPermit>(obj);
                    }
                    else
                    {
                        uow.ManagementRepository.Add<MngParkingPermit>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }

        }

        public MngParkingPermitCE MngParkingPermit_Document(MngParkingPermitCE dt)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.ManagementRepository.MngParkingPermit_Document(dt);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return dt;
        }
    }
}
