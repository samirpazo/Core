using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {

        #region HmnBiometricWorker_P
        public DataTableAdapter HmnBiometricWorker_P(DataTableRequest dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnBiometricWorker_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        #endregion

        #region HmnBiometricWorker_listWorkersByBiometric
        public List<HmnBiometricWorkerCE> HmnBiometricWorker_listWorkersByBiometric(int BieID)
        {
            try
            {
                List<HmnBiometricWorkerCE> list = new List<HmnBiometricWorkerCE>();
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    list = uow.HumanResourceRepository.HmnBiometricWorker_listWorkersByBiometric(BieID);
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        #endregion

        #region HmnBiometricWorker_S
        public HmnBiometricWorker HmnBiometricWorker_S(HmnBiometricWorker obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.BiwID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnBiometricWorker>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnBiometricWorker>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }
        #endregion

        #region HmnBiometricWorker_CheckBiometricWorkerExists
        public Boolean HmnBiometricWorker_CheckBiometricWorkerExists(int WkrID, int BieID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnBiometricWorker_CheckBiometricWorkerExists(WkrID, BieID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region HmnBiometricWorkerFingerPrint_L
        public List<HmnBiometricWorkerFingerPrintCE> HmnBiometricWorkerFingerPrint_L(int NtpID)
        {
            try
            {
                List<HmnBiometricWorkerFingerPrintCE> list = new List<HmnBiometricWorkerFingerPrintCE>();
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    list = uow.HumanResourceRepository.HmnBiometricWorkerFingerPrint_L(NtpID);
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        #endregion

        #region HmnBiometricWorker_removeWorkerOfBiometric
        public HmnBiometricWorker HmnBiometricWorker_removeWorkerOfBiometric(HmnBiometricWorker obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.BiwID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnBiometricWorker>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnBiometricWorker>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }
        #endregion

        #region ChangeStatusBiometricWorker
        public bool HmnBiometricWorker_ChangeStatusBiometricWorker(int WkrID, int BieID, int UsrUpdate)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnBiometricWorker_ChangeStatusBiometricWorker(WkrID, BieID, UsrUpdate);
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
