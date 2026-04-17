using System;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        public MngParkingPermitRegister MngParkingPermitRegister_Save(MngParkingPermitRegister obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PkpID != 0)
                    {
                        uow.ManagementRepository.Attach<MngParkingPermitRegister>(obj);
                    }
                    else
                    {
                        uow.ManagementRepository.Add<MngParkingPermitRegister>(obj);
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

        public DataTableAdapter MngParkingPermitRegister_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ManagementRepository.MngParkingPermitRegister_P(dr);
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

        public DataTable ReportPDF(MngParkingPermitRegisterCE obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.ReportPDF(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
