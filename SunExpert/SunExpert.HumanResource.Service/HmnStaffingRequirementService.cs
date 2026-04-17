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
        #region Save HmnStaffingRequirement
        public HmnStaffingRequirement HmnStaffingRequirement_Save(HmnStaffingRequirement obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.ReqID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnStaffingRequirement>(obj);
                        foreach (var projection in obj.Projections)
                        {
                            uow.HumanResourceRepository.Attach<HmnWeeklyProjection>(projection);
                        }

                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnStaffingRequirement>(obj);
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

        #region Pagination HmnStaffingRequirement
        public DataTableAdapter HmnStaffingRequirement_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnStaffingRequirement_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        
        #region List HmnStaffingRequirement
        public List<HmnStaffingRequirementCE> HmnStaffingRequirement_L()
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnStaffingRequirement_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Buscar por HmnStaffingRequirement_ByReqID
        public HmnStaffingRequirementCE HmnStaffingRequirement_ByReqID(int ReqID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnStaffingRequirement_ByReqID(ReqID);
                }
                catch(Exception e)
                {
                    LogHelper.Log(LogTarget.File, e);
                    throw e;
                }
            }
        }
        #endregion
    }
}