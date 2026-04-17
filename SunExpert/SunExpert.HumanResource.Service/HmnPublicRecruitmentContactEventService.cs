using System;
using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region Save HmnPublicRecruitmentContactEvent
        public HmnPublicRecruitmentContactEvent HmnPublicRecruitmentContactEvent_Save(HmnPublicRecruitmentContactEvent obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.EventID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnPublicRecruitmentContactEvent>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnPublicRecruitmentContactEvent>(obj);
                    }
                    uow.SaveChangesTransaction();

                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Pagination HmnPublicRecruitmentContactEvent
        public DataTableAdapter HmnPublicRecruitmentContactEvent_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnPublicRecruitmentContactEvent_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        
        #region List HmnPublicRecruitmentContactEvent
        public List<HmnPublicRecruitmentContactEventCE> HmnPublicRecruitmentContactEvent_L()
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnPublicRecruitmentContactEvent_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}