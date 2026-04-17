using System;
using System.Data;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public DataTableAdapter GenSystem_P(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenSystem_P(dt);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
        public void GenSystem_Save(GenSystem obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenSystem>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTableAdapter GenSystemComponent_P(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenSystemComponent_P(dt);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
        public void GenSystemComponent_save(GenSystemComponent obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenSystemComponent>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTableAdapter GenZoneCompany_P(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenZoneCompany_P(dt);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
        public void GenZoneCompany_Save(GenZoneCompany obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenZoneCompany>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        //inicio ingrid
        public DataTable GenZoneCompanyReportReceive()
        {
            DataTable dt = new DataTable();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.GeneralRepository.GenZoneCompanyReportReceive();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        //fin ingrid

    }
}
