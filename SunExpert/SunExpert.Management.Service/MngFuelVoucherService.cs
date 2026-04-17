using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        #region MngFuelVoucher
        public MngFuelVoucherCE MngFuelVoucherCERecord(MngFuelVoucherCE obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.ManagementRepository.MngFuelVoucherCERecord(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        public DataTableAdapter MngFuelVoucherCEPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngFuelVoucherCEPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public void MngFuelVouchersInsert(List<MngFuelVoucher> ins, int usrCreate)
        {
            ins.All(x =>
            {
                x.UsrCreateID = usrCreate;
                return true;
            });


            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<MngFuelVoucher>(ins);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public MngFuelVoucher MngFuelVoucherInsert(MngFuelVoucher ins, int usrCreate)
        {
            ins.UsrCreateID = usrCreate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<MngFuelVoucher>(ins);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return ins;
        }
        public MngFuelVoucher MngFuelVoucherUpdate(MngFuelVoucher ins, int usrUpdate)
        {
            ins.UsrUpdateID = usrUpdate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<MngFuelVoucher>(ins);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return ins;
        }

        #endregion
    }
}
