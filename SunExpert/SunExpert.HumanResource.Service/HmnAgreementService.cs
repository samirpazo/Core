using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;



namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnAgreement_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    var abp = uow.HumanResourceRepository.HmnAgreement_P(dt);
                    return abp;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public int CreateWorkerInsert(HmnWorkert ntp, int usrCreate)
        {
            ntp.UsrCreateID = usrCreate;
            ntp.UsrUpdateID = usrCreate;

            //if (ntp.Health != null)
            //{
            //    ntp.Health.UsrCreateID = usrCreate;
            //    ntp.Health.UsrUpdateID = usrCreate;
            //}
            //if (ntp.BankAccounts != null )
            //{
            //    ntp.BankAccounts.UsrCreateID = usrCreate;
            //    ntp.BankAccounts.UsrUpdateID = usrCreate;
            //}
            //if (ntp.Agreement != null)
            //{
            //    ntp.Agreement.UsrCreateID = usrCreate;
            //    ntp.Agreement.UsrUpdateID = usrCreate;
            //}
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (ntp.WkrID == 0)
                        uow.Add<HmnWorkert>(ntp);
                    else uow.Attach<HmnWorkert>(ntp);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return ntp.WkrID;
        }

        public HmnWorkertCE HmnworkerPersonCE_ByWkrID(int WkrID, int AgtID)
        {
            HmnWorkertCE dta = new HmnWorkertCE();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnworkerPersonCE_ByWkrID(WkrID, AgtID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public List<HmnPositionCE> HmnPosition_List(HmnPositionFilter obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnPosition_List(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

        }
        public HmnAgreementCE HmnContractByWkrID(int WkrID)
        {
            HmnAgreementCE dta = new HmnAgreementCE();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnContractByWkrID(WkrID);                    
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public void HmnWorkerFingerprint_S(HmnWorkerFingerprint obj, int requestID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.WfpID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnWorkerFingerprint>(obj);
                    }
                    else
                    {

                        uow.HumanResourceRepository.Add<HmnWorkerFingerprint>(obj);
                    }


                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {

                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public int HmnWorkerFingerprintTemp_S(HmnWorkerFingerprintTemp obj, int requestID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.WftID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnWorkerFingerprintTemp>(obj);
                    }
                    else
                    {

                        uow.HumanResourceRepository.Add<HmnWorkerFingerprintTemp>(obj);
                    }


                    uow.SaveChangesTransaction();

                    //var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    //var hub = connection.CreateHubProxy("notification");
                    //connection.Start().Wait();
                    //hub.Invoke("SendMessageTagfingerprint",
                    //    "fingerprintData"
                    //    );
                }
                catch (Exception ex)
                {

                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return obj.WftID;
            }
        }
        public List<HmnWorkerFingerprintTemp> HmnWorkerFingerprintTemp_L(string document)
        {
            List<HmnWorkerFingerprintTemp> dta = new List<HmnWorkerFingerprintTemp>();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnWorkerFingerprintTemp_L(document);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public List<HmnWorkerFingerprint> HmnWorkerFingerprint_List(int NtpID)
        {
            List<HmnWorkerFingerprint> dta = new List<HmnWorkerFingerprint>();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnWorkerFingerprint_List(NtpID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }        
        public HmnUserIPConfig HmnUserIPConfig_L(int UsrID)
        {
             HmnUserIPConfig dta = new HmnUserIPConfig();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnUserIPConfig_L(UsrID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int? HmnUserIPConfig_S(HmnUserIPConfig obj, int requestID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.UicID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnUserIPConfig>(obj);
                    }
                    else
                    {

                        uow.HumanResourceRepository.Add<HmnUserIPConfig>(obj);
                    }


                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {

  
                    throw ex.GetBaseException();
                }
                return obj.UicID;
            }
        }

        public HmnContractPrinted HmnAgreement_SaveI(HmnContractPrinted obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.HumanResourceRepository.Add<HmnContractPrinted>(obj);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return obj;
            }
        }

        public List<HmnAgreementCE> HmnAgreement_PI(int AgtID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnAgreement_PI(AgtID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
