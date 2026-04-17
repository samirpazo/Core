using System;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api")]
    public class SystemController : BaseApiController
    {
        IGeneralService _generalService;
        public SystemController(IGeneralService generalService)
        {
            _generalService = generalService;
        }
        [HttpPost]
        [Route("system/pagination")]
        public IHttpActionResult GenSystem_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenSystem_P(dtr);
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



        [HttpPost]
        [Route("system/save")]
        public IHttpActionResult GenSystemSave([FromBody] GenSystem obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _generalService.GenSystem_Save(obj);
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
                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("systemcomponent/pagination")]
        public IHttpActionResult GenSystemComponent_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenSystemComponent_P(dtr);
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
        [HttpPost]
        [Route("systemcomponent/save")]
        public IHttpActionResult GenSystemComponentSave([FromBody] GenSystemComponent obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _generalService.GenSystemComponent_save(obj);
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
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("zonecompany/pagination")]
        public IHttpActionResult GenZoneCompany_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenZoneCompany_P(dtr);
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
        [HttpPost]
        [Route("zonecompany/save")]
        public IHttpActionResult GenZoneCompanySave([FromBody] GenZoneCompany obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _generalService.GenZoneCompany_Save(obj);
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
                return BadRequest(e.Message);
            }
        }
        #region Encargado de Reporte en excel
        //inicio ingrid
        [HttpPost]
        [Route("zonecompany/reportexcel")]
        //  [Authorize]
        public HttpResponseMessage ReportReceive(DataTableRequest dt, int requestID)
        {

            GenZoneCompanyCE obj = new GenZoneCompanyCE();
            DataTable table = null;
            string fileName = "";
            string filter = "";

            if (dt != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    table = _generalService.GenZoneCompanyReportReceive();
                    fileName = "Ubicaciones";
                    filter = "Detalle de Ubicaciones";

                }
            }
            else
            {
                table = new DataTable();
            }
            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(table, fileName, filter).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;
        }
        //fin ingrid
        #endregion
    }
}
