using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Management
{
    [Authorize]
    [RoutePrefix("api/FuelVoucher")]
    public class FuelVoucherController : BaseApiController
    {

        // GET: Campaign
        IManagementService _mangementService;
        public FuelVoucherController(IManagementService mangementService)
        {
            _mangementService = mangementService;
        }
        [HttpPost]
        [Route("")]
        public IHttpActionResult get([FromBody] MngFuelVoucherCE veh, int requestID)
        {
            try
            {
                if (veh != null && requestID > 0)
                {
                    if (veh.VehID > 0)
                    {
                        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                        if (usrCurrent == requestID)
                        {
                            veh = _mangementService.MngFuelVoucherCERecord(veh);

                            return Ok(veh);
                        }
                        else
                            return BadRequest("Credenciales Incorrectas");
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
        public IHttpActionResult MngFuelVoucherPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _mangementService.MngFuelVoucherCEPagination(dtr);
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
        [Route("save")]
        public IHttpActionResult Save([FromBody] MngFuelVoucher flv, int requestID)
        {
            try
            {
                if (flv != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (flv.FlvID > 0)
                            flv = _mangementService.MngFuelVoucherUpdate(flv, requestID);
                        else
                            flv = _mangementService.MngFuelVoucherInsert(flv, requestID);

                        return Ok(new { FlvID = flv.FlvID });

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
        [Route("savemassive")]
        public IHttpActionResult MassiveSave([FromBody] List<MngFuelVoucher> list, int requestID)
        {
            try
            {
                if (list != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        _mangementService.MngFuelVouchersInsert(list, requestID);

                        return Ok();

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