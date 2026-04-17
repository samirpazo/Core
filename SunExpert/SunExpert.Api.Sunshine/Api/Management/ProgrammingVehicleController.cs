using System;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Management
{
    [Authorize]
    [RoutePrefix("api/programmingvehicle")]
    public class ProgrammingVehicleController : BaseApiController
    {

        // GET: Campaign
        IManagementService _mangementService;
        public ProgrammingVehicleController(IManagementService mangementService)
        {
            _mangementService = mangementService;
        }
        [HttpPost]
        [Route("")]
        public IHttpActionResult get([FromBody] MngProgrammingVehicleCE veh, int requestID)
        {
            try
            {
                if (veh != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        veh = _mangementService.MngProgrammingVehicleCERecord(veh);

                        return Ok(veh);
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
        public IHttpActionResult MngprogrammingvehicleCEPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _mangementService.MngProgrammingVehicleCEPagination(dtr);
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
        #region Reportes
        [Route("excel")]

        public HttpResponseMessage MngProgrammingVehicleByReport(DataTableRequest dt, int requestID)
        {

            if (dt != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    MngProgrammingVehicleCE obj = dt.GetFilter<MngProgrammingVehicleCE>();
                    DataTable table;

                    table = _mangementService.MngProgrammingVehicleCEReport(obj);

                    var resp = new HttpResponseMessage()
                    {
                        Content = new StreamContent(this.GetExcelGeneral(table, "HISTORIAL DE PROGRAMACIONES VEHICULARES", obj.PrgTravelInitDate == null ? "SIN FILTRO DE FECHAS " : "" + " DESDE " + ((DateTime)obj.PrgTravelInitDate).ToShortDateString() + " HASTA " + ((DateTime)obj.PrgTravelEndDate).ToShortDateString()).FileStream)
                    };
                    resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    return resp;
                }
                else
                    return null;
            }
            else
                return null;
        }
        #endregion
        [HttpPost]
        [Route("control")]
        public IHttpActionResult MngprogrammingvehicleCEControlPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _mangementService.MngProgrammingVehicleCEControlPagination(dtr);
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
        public IHttpActionResult Save([FromBody] MngProgrammingVehicle veh, int requestID)
        {
            try
            {
                if (veh != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (veh.PrgID > 0)
                            veh = _mangementService.MngProgrammingVehicleUpdate(veh, requestID);
                        else
                            veh = _mangementService.MngProgrammingVehicleInsert(veh, requestID);

                        return Ok(new { PrgID = veh.PrgID });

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