using SunExpert.Helper.Plugin;
using SunExpert.SafetyHealthAtWork.Domain;
using SunExpert.SafetyHealthAtWork.ServiceInterface;
using System;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.SafetyHealthAtWork
{
    [RoutePrefix("api/medicalAptitude")]
    [Authorize]
    public class MedicalAptitudeController : BaseApiController
    {
        private ISafetyHealthAtWorkService _safetyHealthAtWorkService;
        public MedicalAptitudeController(ISafetyHealthAtWorkService _SafetyHealthAtWorkService)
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
        [Route("realtimeQueue")]
        public IHttpActionResult GetRealtimeQueue(
        DateTime? mevDate = null,
        int? areId = null,
        byte? mevStatus = null,
        string search=null)
        {
            try
            {
                var result = _safetyHealthAtWorkService
                    .HmnMedicalEvaluation_RealTime(mevDate, areId, mevStatus,search);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
