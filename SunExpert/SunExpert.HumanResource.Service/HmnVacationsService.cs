using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public List<HmnVacationsListCE> HmnVacations_L(string textSearch, byte isAdmin, int NtpID, int PstID)
        {
            try
            {
                List<HmnVacationsListCE> list = new List<HmnVacationsListCE>();
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    list = uow.HumanResourceRepository.HmnVacations_L(textSearch, isAdmin, NtpID, PstID);
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public List<HmnVacationsDetailExcelCE> HmnVacations_LSD(int? PstBossID, DateTime? VcdBeginDate, DateTime? VcdEndDate)
        {
            try
            {
                List<HmnVacationsDetailExcelCE> list = new List<HmnVacationsDetailExcelCE>();
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    list = uow.HumanResourceRepository.HmnVacations_LSD(PstBossID, VcdBeginDate, VcdEndDate);
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public List<HmnVacationsExcelCE> HmnVacations_LS(HmnVacationsReportFilter filter)
        {
            try
            {
                List<HmnVacationsExcelCE> list = new List<HmnVacationsExcelCE>();
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    list = uow.HumanResourceRepository.HmnVacations_LS(filter);
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public List<HmnVacationsListEventCE> HmnVacations_LE(DateTime firstFormattedDate, DateTime lastFormattedDate, int isAdmin, int PstID)
        {
            try
            {
                List<HmnVacationsListEventCE> list = new List<HmnVacationsListEventCE>();
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    list = uow.HumanResourceRepository.HmnVacations_LE(firstFormattedDate, lastFormattedDate, isAdmin, PstID);
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public DataTableAdapter HmnVacations_P(DataTableRequest dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnVacations_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public HmnVacations HmnVacations_S(HmnVacations obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.VctID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnVacations>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnVacations>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
    }
}
