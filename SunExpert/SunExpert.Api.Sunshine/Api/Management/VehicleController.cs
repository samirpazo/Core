using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Management
{
    [Authorize]
    [RoutePrefix("api/vehicle")]
    public class VehicleController : BaseApiController
    {

        // GET: Campaign
        IManagementService _mangementService;
        public VehicleController(IManagementService mangementService)
        {
            _mangementService = mangementService;
        }
        [HttpPost]
        [Route("")]
        public IHttpActionResult get([FromBody] MngVehicleCE veh, int requestID)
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
                            veh = _mangementService.MngVehicleCERecord(veh);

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
        public IHttpActionResult MngVehicleCEPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _mangementService.MngVehicleCEPagination(dtr);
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
        public IHttpActionResult Save([FromBody] MngVehicle veh, int requestID)
        {
            try
            {
                if (veh != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (veh.VehID > 0)
                            veh = _mangementService.MngVehicleUpdate(veh, requestID);
                        else
                            veh = _mangementService.MngVehicleInsert(veh, requestID);

                        return Ok(new { VehID = veh.VehID });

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
        [Route("list")]
        public IHttpActionResult MngVehicleByList(int requestID, byte typeOperation = 0)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        MngVehicleCE obj = new MngVehicleCE();
                        obj.SecStatus = typeOperation;
                        List<MngVehicleCE> list = _mangementService.MngVehicleCEList(obj);

                        return Ok(list);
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
        [Route("reportexcel")]
        //  [Authorize]
        public HttpResponseMessage ReportReceive([FromBody] DataTableRequest obj)
        {
            try
            {
                MngVehicleCE f = obj.GetFilter<MngVehicleCE>();
                DataTable dt = _mangementService.MngVehicle_R(f);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dt, "Reporte de Áreas", "").FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }

        [HttpPost]
        [Route("searchvehplate")]
        public IHttpActionResult MngVehicleCE_searchVehPlate(MngVehicleCE obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_mangementService.MngVehicleCE_searchVehPlate(obj));
                    }
                    else return BadRequest("Credeciales incorrectas");
                }
                else
                    return BadRequest("Credeciales incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        //URL de consulta web : https://www.soat.com.pe/servicios-soat/
        [HttpPost]
        [Route("verifysoat")]
        public IHttpActionResult MngVehicleVerifySoat(string plate, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        List<MngVehicleSoatResponseCE> list = _mangementService.MngVehicleVerifySoatApi(plate);
                        //MngVehicleSoatResponseCE obj = new MngVehicleSoatResponseCE();
                        //List<MngVehicleSoatResponseCE> list = _mangementService.MngVehicleVerifySoatApi(plate);

                        return Ok(list);
                    }
                    else return BadRequest("Credeciales incorrectas");
                }
                else
                    return BadRequest("Credeciales incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}