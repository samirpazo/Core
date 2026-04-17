using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Data;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        //class HmnAdmonitionService
        #region Admonition
        public HmnAdmonitionCE HmnAdmonitionCERecord(HmnAdmonitionCE obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.HumanResourceRepository.HmnAdmonitionCERecord(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        public DataTableAdapter HmnAdmonitionByPagination(DataTableRequest dtr, HmnAdmonitionCE obj)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnAdmonitionByPagination(dtr, obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public HmnAdmonitionCE HmnAdminitionByNtpID(int NtpID)
        {
            HmnAdmonitionCE dta = new HmnAdmonitionCE();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnAdminitionByNtpID(NtpID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public HmnAdmonition HmnAdmonitionInsert(HmnAdmonition adm, int usrCreate)
        {
            adm.UsrCreateID = usrCreate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<HmnAdmonition>(adm);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return adm;
        }
        public HmnAdmonition HmnAdmonitionUpdate(HmnAdmonition adm, int usrUpdate)
        {
            adm.UsrUpdateID = usrUpdate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<HmnAdmonition>(adm);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return adm;
        }
        public HmnAdmonitionCE HmnAdmonitionCE_Admonition(HmnAdmonitionCE obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.HumanResourceRepository.HmnAdmonitionCE_Admonition(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        public DataTable HmnAdmonitionReportReceive(HmnAdmonitionCE obj)
        {
            DataTable dt = new DataTable();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.HumanResourceRepository.HmnAdmonitionReportReceive(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        #endregion
        #region AdmonitionDocument
        public DataTableAdapter HmnAdmonitionDocumentCEByAdmonitionPagination(DataTableRequest dtr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnAdmonitionDocumentCEByAdmonitionPagination(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public HmnAdmonitionDocument HmnAdmonitionDocumentInsert(HmnAdmonitionDocument adc, int usrCreate)
        {
            adc.UsrCreateID = usrCreate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<HmnAdmonitionDocument>(adc);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException.GetBaseException();
                }
            }

            return adc;
        }
        public HmnAdmonitionDocument HmnAdmonitionDocumentUpdate(HmnAdmonitionDocument adc, int usrUpdate)
        {
            adc.UsrUpdateID = usrUpdate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<HmnAdmonitionDocument>(adc);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return adc;
        }
        #endregion

        public HmnAdmonitionCE HmnAdmonition_changeStatus(HmnAdmonitionCE obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.HumanResourceRepository.HmnAdmonition_changeStatus(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
    }
}
