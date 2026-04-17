using Microsoft.AspNet.SignalR.Client;
using SunExpert.Helper.Plugin;
using SunExpert.SafetyHealthAtWork.Domain;
using SunExpert.SafetyHealthAtWork.ServiceInterface;
using System;
using System.Configuration;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.SafetyHealthAtWork
{
    [RoutePrefix("api/sfw/medicalhistory")]
    [Authorize]
    public class MedicalHistoryController : BaseApiController
    {
        private ISafetyHealthAtWorkService _safetyHealthAtWorkService;
        public MedicalHistoryController(ISafetyHealthAtWorkService _SafetyHealthAtWorkService)
        {
            this._safetyHealthAtWorkService = _SafetyHealthAtWorkService;
        }
        [HttpPost]
        [Route("save")]
        //   [Authorize]
        public IHttpActionResult Save(HmnMedicalEvaluation obj)
        {
            try
            {
                _safetyHealthAtWorkService.HmnMedicalEvaluation_Save(obj);

                // Enviar notificación SignalR usando el Hub directamente
                try
                {
                    System.Diagnostics.Debug.WriteLine("[SignalR] Enviando notificación desde Save()");
                    Hubs.Notification.NotifyMedicalQueueUpdate();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[SignalR] Error: {ex.Message}");
                }

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("pagination")]
        //  [Authorize]
        public IHttpActionResult Pagination(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter dt = _safetyHealthAtWorkService.HmnMedicalEvaluation_P(dtr);

                return Ok(dt);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("getByWorker")]
        public IHttpActionResult GetByWorker(string PrsDocumentNumber)
        {
            try
            {
                var result = _safetyHealthAtWorkService.HmnMedicalEvaluationByWorker_P(PrsDocumentNumber);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("getLastHistory")]
        public IHttpActionResult GetLastHistory(string PrsDocumentNumber)
        {
            try
            {
                var result = _safetyHealthAtWorkService.HmnMedicalEvaluationLast_P(PrsDocumentNumber);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Devuelve el historial de cambios de una historia clínica (todas las versiones almacenadas).
        /// </summary>
        /// <param name="mevId">Identificador de la evaluación (MevID).</param>
        /// <returns>Listado de versiones de la evaluación médica.</returns>
        [HttpGet]
        [Route("getHistoryChanges")]
        public IHttpActionResult GetHistoryChanges(int mevId)
        {
            try
            {
                var result = _safetyHealthAtWorkService.HmnMedicalEvaluationHistory_P(mevId);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("validateHistory")]
        public IHttpActionResult ValidateHistory(ValidationHistory obj,int UsrValidateID)
        {
            try
            {
                _safetyHealthAtWorkService.HmnMedicalEvaluation_ValidationHistory(obj);

                // Enviar notificación SignalR usando el Hub directamente
                try
                {
                    System.Diagnostics.Debug.WriteLine("[SignalR] Enviando notificación desde ValidateHistory()");
                    Hubs.Notification.NotifyMedicalQueueUpdate();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[SignalR] Error: {ex.Message}");
                }

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("getNumerationCode")]
        public IHttpActionResult GetNumerationCode(string PrsDocumentNumber, int UsrID)
        {
            try
            {
                var result = _safetyHealthAtWorkService.GetNumerationCode(PrsDocumentNumber);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


    }
}
