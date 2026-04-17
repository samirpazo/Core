using System;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        #region MngVehicle

        public MngProgrammingVehicle MngProgrammingVehicleInsert(MngProgrammingVehicle ins, int usrCreate)
        {
            ins.UsrCreateID = usrCreate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<MngProgrammingVehicle>(ins);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return ins;
        }

        public MngProgrammingVehicle MngProgrammingVehicleUpdate(MngProgrammingVehicle ins, int usrUpdate)
        {
            ins.UsrUpdateID = usrUpdate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<MngProgrammingVehicle>(ins);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return ins;
        }

        public MngProgrammingVehicleCE MngProgrammingVehicleCERecord(MngProgrammingVehicleCE obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.ManagementRepository.MngProgrammingVehicleCERecord(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }

        public DataTableAdapter MngProgrammingVehicleCEPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngProgrammingVehicleCEPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public DataTableAdapter MngProgrammingVehicleCEControlPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngProgrammingVehicleCEControlPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public DataTable MngProgrammingVehicleCEReport(MngProgrammingVehicleCE obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngProgrammingVehicleCEReport(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion
    }
}
