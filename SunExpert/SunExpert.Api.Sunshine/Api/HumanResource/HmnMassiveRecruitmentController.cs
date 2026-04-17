using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.Helper.Plugin;
using System;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/HmnMassiveRecruitment")]
    public class HmnMassiveRecruitmentController : BaseApiController
    {
        IHumanResourceService _service;

        public HmnMassiveRecruitmentController(IHumanResourceService service)
        {
            _service = service;
        }

        #region Create Massive Recruitment
        [Authorize]
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnMassiveRecruitment_Save([FromBody] HmnMassiveRecruitment obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj.MrcUUID = Guid.NewGuid().ToString();
                        obj.UsrCreateID = requestID;
                        obj = _service.HmnMassiveRecruitment_I(obj);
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

        #region Pagination
        [Authorize]
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnMassiveRecruitment_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var result = _service.HmnMassiveRecruitment_P(dtr);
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

        #region Get Massive Recruitment by UUID (Public Link)
        [AllowAnonymous]
        [HttpPost]
        [Route("byUUID")]
        public IHttpActionResult HmnMassiveRecruitment_ByUUID(string MrcUUID)
        {
            try
            {
                if (!string.IsNullOrEmpty(MrcUUID))
                {
                    var result = _service.HmnMassiveRecruitment_ByUUID(MrcUUID);

                    if (result != null)
                    {
                        return Ok(result);
                    }
                    else
                        return NotFound();
                }
                else
                    return BadRequest("UUID inválido");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Get Available Positions
        [AllowAnonymous]
        [HttpPost]
        [Route("GetAvailablePositions")]
        public IHttpActionResult HmnMassiveRecruitment_GetAvailablePositions(int CmpID)
        {
            try
            {
                if (CmpID > 0)
                {
                    var result = _service.HmnMassiveRecruitment_GetAvailablePositions(CmpID);
                    return Ok(result);
                }
                else
                    return BadRequest("ID de campaña inválido");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion
    }
}
