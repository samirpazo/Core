using SunExpert.General.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region Create/Insert HmnMassiveRecruitment
        public HmnMassiveRecruitment HmnMassiveRecruitment_I(HmnMassiveRecruitment obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.HumanResourceRepository.Add<HmnMassiveRecruitment>(obj);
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

        #region Pagination HmnMassiveRecruitment
        public DataTableAdapter HmnMassiveRecruitment_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnMassiveRecruitment_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Get HmnMassiveRecruitment by UUID
        public HmnMassiveRecruitmentCE HmnMassiveRecruitment_ByUUID(string UUID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnMassiveRecruitment_ByUUID(UUID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Get Available Positions for Massive Recruitment
        public List<GenPositionCE> HmnMassiveRecruitment_GetAvailablePositions(int CmpID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnMassiveRecruitment_GetAvailablePositions(CmpID);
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
