using System;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.Service;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.DinningHall
{
    [RoutePrefix("api/dinninghall/menutypeworker")]
    [Authorize]
    public class MenuTypeWorkerController : BaseApiController
    {
        IDinningHallService _generalService;
        public MenuTypeWorkerController() => _generalService = (IDinningHallService)(new DinningHallService());
        [HttpPost]
        [Route("save")]
        //  
        public IHttpActionResult Save([FromBody] MenuTypeWorker obj, int usr)
        {
            try
            {
                int MnwID = _generalService.MenuTypeWorkerSave(obj, usr);

                return Ok(MnwID);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("reportexcel")]
        public HttpResponseMessage MenuTypeWorkerReport(DataTableRequest dtr)
        {

            DataTable menus = _generalService.MenuTypeWorkerReport(dtr);

            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(menus, "REPORTE DE ASIGNACIÓN DE PLATOS", "").FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;

        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult Pagination(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter menus = _generalService.MenuTypeWorkerPagination(dtr);

                return Ok(menus);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("workerpagination")]
        public IHttpActionResult WorkerPagination(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter menus = _generalService.MenuTypeWorkerUnassignedPagination(dtr);

                return Ok(menus);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("workerlist")]
        public IHttpActionResult HmnWorkerCE_L(MngWorkerCE filter, int requestID)
        {
            try
            {
                var menus = _generalService.HmnWorkerCE_L(filter);

                return Ok(menus);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
