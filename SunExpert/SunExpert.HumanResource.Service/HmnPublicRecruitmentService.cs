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
        #region Save HmnPublicRecruitment
        public HmnPublicRecruitment HmnPublicRecruitment_Save(HmnPublicRecruitment obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PmaID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnPublicRecruitment>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnPublicRecruitment>(obj);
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

        #region Pagination HmnPublicRecruitment
        public DataTableAdapter HmnPublicRecruitment_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnPublicRecruitment_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        
        #region List HmnPublicRecruitment
        public List<HmnPublicRecruitmentCE> HmnPublicRecruitment_L(int? mrcID = null)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnPublicRecruitment_L(mrcID);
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