using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Management
{
    [RoutePrefix("api/mngparkingpermit")]
    public class MngParkingPermitController : BaseApiController
    {
        IManagementService _mangementService;
        public MngParkingPermitController(IManagementService mangementService)
        {
            _mangementService = mangementService;
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult MngParkingPermit_Save(MngParkingPermit park, int requestID)
        {
            try
            {
                if (park != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_mangementService.MngParkingPermit_Save(park));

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

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult MngParkingPermitPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _mangementService.MngParkingPermitPagination(dtr);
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
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("validateaccess")]
        public IHttpActionResult ValidateAccess(MngParkingPermitCE park, int requestID)
        {
            try
            {
                if (park != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_mangementService.ValidateAccess(park));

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

        [HttpPost]
        [Route("getdocument")]
        public IHttpActionResult MngParkingPermit_Document(MngParkingPermitCE park, int requestID)
        {
            try
            {
                if (park != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_mangementService.MngParkingPermit_Document(park));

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
    }
}
