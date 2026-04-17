using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using Newtonsoft.Json;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.Service;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;


namespace SunExpert.Api.Sunshine.Api.DinningHall
{
    [RoutePrefix("api/dinninghall/menudaily")]
    [Authorize]
    public class MenuDailyController : BaseApiController
    {
        IDinningHallService _dinningHallService;
        public MenuDailyController() => _dinningHallService = (IDinningHallService)(new DinningHallService());
        [HttpPost]
        [Route("save")]
        //  
        public IHttpActionResult Save([FromBody] MenuDaily obj, int usr)
        {
            try
            {
                int MntID = _dinningHallService.DghMenuDailySave(obj, usr);
                return Ok(MntID);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("realtime")]
        //  
        public IHttpActionResult realtime()
        {
            try
            {
                _dinningHallService.MenuDailyDependency();
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("NoDailyByDate")]
        public IHttpActionResult ListnoDailyByDate(DataTableRequest dtr)
        {
            try
            {
                var json = JsonConvert.SerializeObject(dtr.filter);
                MenuDailyCE obj = JsonConvert.DeserializeObject<MenuDailyCE>(json);
                DataTableAdapter menus = _dinningHallService.DghMenuNoDailyByDate(dtr, obj);

                return Ok(menus);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("programacionporid")]
        public IHttpActionResult menuDailyByID(int MndID)
        {
            try

            {
                MenuDailyCE menu = _dinningHallService.MenuDailyByID(MndID);

                return Ok(menu);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("approval")]
        public IHttpActionResult MenuDailyAppoval(MenuDailyCE obj)
        {
            try
            {
                _dinningHallService.MenuDailyApproval(obj);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("ListHigherNow")]
        public IHttpActionResult ListnoDailyByDate()
        {
            try
            {
                List<MenuDailyCE> menus = _dinningHallService.MenuDailyListHigherNow();

                return Ok(menus);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("Pagination")]
        public IHttpActionResult pagination(DataTableRequest dtr)
        {
            try
            {
                var json = JsonConvert.SerializeObject(dtr.filter);
                MenuDailyCE obj = JsonConvert.DeserializeObject<MenuDailyCE>(json);
                DataTableAdapter menus = _dinningHallService.DghMenuDailyPagination(dtr, obj);
                return Ok(menus);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("report")]
        public HttpResponseMessage Report(DateTime begin, DateTime end)
        {
            MenuDailyCE obj = new MenuDailyCE { MndDateBegin = begin, MndDateEnd = end };
            DataTable menus = _dinningHallService.DghMenuDailyReport(obj);
            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral
                (menus, "REPORTE DE PROGRAMACIONES DE MENÚ", "DESDE " + begin.ToString("yyyy-MM-dd") + " HASTA " + end.ToString("yyyy-MM-dd")).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;

        }
    }
}
