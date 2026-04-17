using System;
using System.Web;
using System.Web.Http;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnCandidateInterviewResponse")]
    public class HmnCandidateInterviewResponseController : BaseApiController
    {
        IHumanResourceService _service;

        public HmnCandidateInterviewResponseController(IHumanResourceService service)
        {
            _service = service;
        }

        #region Save Interview Responses
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnCandidateInterviewResponse_Save([FromBody] dynamic data, int requestID)
        {
            try
            {
                if (data != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        int cprID = data["cprID"];
                        string responsesJSON = data["responsesJSON"];

                        int result = _service.HmnCandidateInterviewResponse_Save(cprID, responsesJSON, requestID);
                        return Ok(new { success = true, rowsAffected = result, message = "Respuestas de entrevista guardadas" });
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Get Interview Responses by Candidate
        [HttpPost]
        [Route("getByCprID")]
        public IHttpActionResult HmnCandidateInterviewResponse_ByCprID(int CprID, int requestID)
        {
            try
            {
                if (CprID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnCandidateInterviewResponse_ByCprID(CprID);
                        return Ok(result);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Datos inválidos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion
    }
}
