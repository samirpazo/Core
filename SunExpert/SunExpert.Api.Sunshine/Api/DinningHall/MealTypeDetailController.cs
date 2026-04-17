using System;
using System.Web.Http;
using Newtonsoft.Json;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.Service;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.DinningHall
{
    [RoutePrefix("api/dinninghall/mealtypedetail")]
    [Authorize]
    public class MealTypeDetailController : BaseApiController
    {
        IDinningHallService _dinningHallService;
        public MealTypeDetailController() => _dinningHallService = (IDinningHallService)(new DinningHallService());
        [HttpPost]
        [Route("save")]
        //   [Authorize]
        public IHttpActionResult Save([FromBody] MealTypeDetail obj, int usr)
        {
            try
            {
                int MntID = _dinningHallService.MngMealTypeDetailSave(obj, usr);
                return Ok(MntID);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("pagination")]
        //  [Authorize]
        public IHttpActionResult Pagination(Helper.Plugin.DataTableRequest dtr)
        {
            try
            {
                var json = JsonConvert.SerializeObject(dtr.filter);
                MealTypeDetail obj = JsonConvert.DeserializeObject<MealTypeDetail>(json);
                DataTableAdapter menus = _dinningHallService.MngMealTypeDetailList(obj);
                return Ok(menus);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
