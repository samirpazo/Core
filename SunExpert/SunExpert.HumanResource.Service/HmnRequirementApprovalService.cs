using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region Save HmnRequirementApproval
        public HmnRequirementApproval HmnRequirementApproval_Save(HmnRequirementApproval obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RapID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnRequirementApproval>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnRequirementApproval>(obj);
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

        #region Pagination HmnRequirementApproval
        public DataTableAdapter HmnRequirementApproval_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnRequirementApproval_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        
        #region List HmnRequirementApproval
        public List<HmnRequirementApprovalCE> HmnRequirementApproval_L()
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnRequirementApproval_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region ByReqID HmnRequirementApproval
        public List<HmnRequirementApprovalCE> HmnRequirementApproval_ByReqID(int reqID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnRequirementApproval_ByReqID(reqID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region SaveBatch HmnRequirementApproval
        public void HmnRequirementApproval_SaveBatch(int reqID, string approvalsJson, int usrCreateID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.HumanResourceRepository.HmnRequirementApproval_SaveBatch(reqID, approvalsJson, usrCreateID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region GetCircuit HmnRequirementApproval
        public List<HmnRequirementApprovalCE> HmnRequirementApproval_GetCircuit(int reqID, int reqPstID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnRequirementApproval_GetCircuit(reqID, reqPstID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Approve HmnRequirementApproval
        public void HmnRequirementApproval_Approve(HmnRequirementApproval requirementApproval)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.HumanResourceRepository.HmnRequirementApproval_Approve(requirementApproval);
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
