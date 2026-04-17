using System;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Management
{
    [Authorize]
    [RoutePrefix("api/MngAuthExEpp")]
    public class MngAuthExitEquipController : BaseApiController
    {
        IManagementService _mangementService;
        public MngAuthExitEquipController(IManagementService mangementService)
        {
            _mangementService = mangementService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult MngAuthExitEquip_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _mangementService.MngAuthExitEquip_P(dtr);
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
        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult MngAuthExitEquip_Save(MngAuthorizedExitEquipment obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    var data = _mangementService.MngAuthExitEquip_Save(obj);


                    return Ok(data);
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

        [HttpPost]
        [Route("List")]
        public IHttpActionResult MngAuthExitEquip_List(MngAuthorizedExitEquipmentCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _mangementService.MngAuthExitEquip_List(obj);
                        return Ok(model);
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
        [Route("ListPDF")]
        public IHttpActionResult MngAuthExitEquip_ListPDF(MngAuthorizedExitEquipmentCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var model = _mangementService.MngAuthExitEquip_ListPDF(obj);
                        return Ok(model);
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
    }
}