using Microsoft.AspNet.SignalR.Client;
using SunExpert.Helper.Plugin;
using SunExpert.SafetyHealthAtWork.Domain;
using SunExpert.SafetyHealthAtWork.RepositoryInterface.Uow;
using SunExpert.SafetyHealthAtWork.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace SunExpert.SafetyHealthAtWork.Service
{
    public partial class SafetyHealthAtWorkService : ISafetyHealthAtWorkService
    {
        public void HmnMedicalEvaluation_Save(HmnMedicalEvaluation obj)
        {
            using (ISafetyHealthAtWorkUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

                    if (obj.MevID == 0)
                    {
                        uow.Add<HmnMedicalEvaluation>(obj);
                        uow.SaveChanges();
                    }
                    else
                    {
                        uow.Attach<HmnMedicalEvaluation>(obj);
                        uow.SaveChanges();
                    }
                    uow.Commit();
                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTableAdapter HmnMedicalEvaluation_P(DataTableRequest dr)
        {
            using (ISafetyHealthAtWorkUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SafetyHealthAtWorkRepository.HmnMedicalEvaluation_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public List<HmnMedicalEvaluationCE> HmnMedicalEvaluationByWorker_P(string PrsDocumentNumber)
        {
            using (ISafetyHealthAtWorkUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SafetyHealthAtWorkRepository.HmnMedicalEvaluationByWorker_P(PrsDocumentNumber);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public HmnMedicalEvaluationCE HmnMedicalEvaluationLast_P(string DocNumber)
        {
            using (ISafetyHealthAtWorkUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SafetyHealthAtWorkRepository.HmnMedicalEvaluationHistoryLast_P(DocNumber);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<HmnMedicalEvaluationHistoryCE> HmnMedicalEvaluationHistory_P(int mevId)
        {
            using (ISafetyHealthAtWorkUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SafetyHealthAtWorkRepository.HmnMedicalEvaluationHistory_P(mevId);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public void HmnMedicalEvaluation_ValidationHistory(ValidationHistory validationHistory)
        {
            using (ISafetyHealthAtWorkUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.SafetyHealthAtWorkRepository.HmnMedicalEvaluation_ValidationHistory(validationHistory);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            // Notificar en tiempo real (best-effort)
            try
            {
                using (var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]))
                {
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("SendMessageMedicalQueue", "updateMedicalQueue");
                }
            }
            catch
            {
                // si falla la notificación, no romper la validación
            }
        }
        public List<HmnMedicalEvaluationCE> HmnMedicalEvaluation_RealTime(
            DateTime? mevDate,
            int? areId,
            byte? mevStatus,
        string search = null)
        {
            using (ISafetyHealthAtWorkUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SafetyHealthAtWorkRepository
                              .HmnMedicalEvaluation_RealTime(mevDate, areId, mevStatus,search);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public string GetNumerationCode(string PrsDocumentNumber)
        {
            using (ISafetyHealthAtWorkUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SafetyHealthAtWorkRepository.GetNumerationCode(PrsDocumentNumber);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

        }
    }
}
