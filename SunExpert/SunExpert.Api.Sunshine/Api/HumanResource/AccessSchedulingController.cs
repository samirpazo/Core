using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [RoutePrefix("api/humanresource/accessscheduling")]
    [Authorize]
    public class AccessSchedulingController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public AccessSchedulingController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnAdminitionByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    HmnAccessSchedulingCE filter = dtr.GetFilter<HmnAccessSchedulingCE>();
                    DataTableAdapter dta = _humanresourceService.HmnAccessSchedulingPagination(dtr, filter);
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
        [HttpPost]
        [Route("save")]
        public IHttpActionResult Create([FromBody] HmnAccessScheduling adm, int usrID)
        {
            try
            {
                if (adm != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == usrID)
                    {
                        _humanresourceService.HmnAccessSchedulingSaveEdit(adm, usrID);
                        return Ok();

                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("saveMassive")]
        public IHttpActionResult Create([FromBody] List<HmnAccessScheduling> adm, int usrID)
        {
            try
            {
                if (adm != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == usrID)
                    {
                        _humanresourceService.HmnAccessSchedulingSave(adm, usrID);
                        return Ok();

                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [Route("report")]
        //  [Authorize]
        public HttpResponseMessage HmnAccessSchedulingReport(DataTableRequest dt)
        {

            HmnAccessSchedulingCE mc = dt.GetFilter<HmnAccessSchedulingCE>();
            DataTable obj = _humanresourceService.HmnAccessSchedulingReport(dt, mc);

            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(obj, "REPORTE DE ACCESOS PROGRAMADOS", " DESDE " +
                mc.AcsBegin.ToString("yyyy-MM-dd") + " HASTA " + mc.AcsEnd.ToString("yyyy-MM-dd")).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;

        }
    }
}
