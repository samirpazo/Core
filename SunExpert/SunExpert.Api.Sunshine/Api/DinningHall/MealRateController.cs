using System;
using System.Web.Http;
using Newtonsoft.Json;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.Service;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.DinningHall
{
    [RoutePrefix("api/dinninghall/mealrate")]
    [Authorize]
    public class MealRateController : BaseApiController
    {
        IDinningHallService _dinningHallService;
        public MealRateController() => _dinningHallService = (IDinningHallService)(new DinningHallService());
        [HttpPost]
        [Route("save")]
        //   [Authorize]
        public IHttpActionResult Save([FromBody] MealRate obj, int usr)
        {
            try
            {
                int MntID = _dinningHallService.MngMealRateSave(obj, usr);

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
                MealRate obj = JsonConvert.DeserializeObject<MealRate>(json);

                DataTableAdapter menus = _dinningHallService.MngMealRateList(obj);

                return Ok(menus);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
