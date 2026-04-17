using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/hmnoccupationalgroup")]
    public class HmnOccupationalGroupController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public HmnOccupationalGroupController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        #region save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnOccupationalGroup_S([FromBody] HmnOccupationalGroup obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj.UsrCreateID = requestID;
                        obj = _humanresourceService.HmnOccupationalGroup_S(obj);

                        return Ok(obj);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
        #endregion

        #region paginate
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnOccupationalGroup_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _humanresourceService.HmnOccupationalGroup_P(dtr);
                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

        #region list
        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnOccupationalGroup_L([FromUri] int requestID)
        {
            try
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    List<HmnOccupationalGroupCE> dta = _humanresourceService.HmnOccupationalGroup_L();
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        #endregion

    }
}