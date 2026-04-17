using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnVaccineByPagination(DataTableRequest dtr, HmnVaccineCE obj)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnVaccineByPagination(dtr, obj);
                }
                catch (Exception ex)
                {
                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public HmnVaccineCE HmnVaccineCERecord(HmnVaccineCE obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.HumanResourceRepository.HmnVaccineCERecord(obj);
                }
                catch (Exception ex)
                {
                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }
        public HmnVaccine HmnVaccineInsert(HmnVaccine vac, int usrCreate)
        {
            vac.UsrCreateID = usrCreate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<HmnVaccine>(vac);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return vac;
        }
        public HmnVaccine HmnVaccineUpdate(HmnVaccine vac, int usrUpdate)
        {
            vac.UsrUpdateID = usrUpdate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<HmnVaccine>(vac);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return vac;
        }
        public HmnVaccineCE HmnVaccineCE_Vaccine(HmnVaccineCE obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.HumanResourceRepository.HmnVaccineCE_Vaccine(obj);
                }
                catch (Exception ex)
                {
                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return obj;
        }
        public DataTable HmnVaccineReportReceive()
        {
            DataTable dt = new DataTable();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.HumanResourceRepository.HmnVaccineReportReceive();
                }
                catch (Exception ex)
                {
                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return dt;
        }


        public void HmnVaccineSaveMassive(List<HmnVaccineMassive> list)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<HmnVaccineMassive>(list);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
