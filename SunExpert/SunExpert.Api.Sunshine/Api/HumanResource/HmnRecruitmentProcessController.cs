using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnRecruitmentProcess")]
    public class HmnRecruitmentProcessController : BaseApiController
    {
        IHumanResourceService _service;

        public HmnRecruitmentProcessController(IHumanResourceService service)
        {
            _service = service;
        }

        #region Save/Create Recruitment Process
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnRecruitmentProcess_Save([FromBody] HmnRecruitmentProcess obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj.UsrCreateID = requestID;
                        obj = _service.HmnRecruitmentProcess_I(obj);
                        return Ok(obj);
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

        #region List Recruitment Processes Paginated
        [HttpPost]
        [Route("paginate")]
        public IHttpActionResult HmnRecruitmentProcess_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnRecruitmentProcess_P(dtr);
                        return Ok(result);
                    }
                    return BadRequest("Credenciales Incorrectas");
                }
                return BadRequest("Datos nulos");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Get Recruitment Process by ID
        [HttpPost]
        [Route("byID")]
        public IHttpActionResult HmnRecruitmentProcess_ByID(int RprID, int requestID)
        {
            try
            {
                if (RprID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnRecruitmentProcess_ByID(RprID);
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

        #region Update Recruitment Process
        [HttpPost]
        [Route("update")]
        public IHttpActionResult HmnRecruitmentProcess_U([FromBody] HmnRecruitmentProcess obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj = _service.HmnRecruitmentProcess_U(obj);
                        return Ok(obj);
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

        #region Get Candidates by Recruitment Process
        [HttpPost]
        [Route("getCandidates")]
        public IHttpActionResult HmnCandidateProcess_ByRprID(int RprID, int requestID)
        {
            try
            {
                if (RprID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnCandidateProcess_ByRprID(RprID);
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

        #region Get Interview Questions (DefID 1625)
        [HttpPost]
        [Route("getInterviewQuestions")]
        public IHttpActionResult HmnCandidateProcess_GetInterviewQuestions(int RprID, int requestID)
        {
            // ✅ Obtener preguntas preliminares para entrevista basadas en el RprID
            try
            {
                if (RprID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnCandidateProcess_GetInterviewQuestions(RprID);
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

        #region get interview questions by Requirement ID
        [HttpPost]
        [Route("ExportInterviewByRequirement")]
        public IHttpActionResult HmnCandidateProcess_ExportInterviewByRequirement(int ReqID, int requestID)
        {
            // ✅ Obtener preguntas preliminares para entrevista basadas en el ReqID
            try
            {
                if (ReqID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnCandidateProcess_ExportInterviewByRequirement(ReqID);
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
