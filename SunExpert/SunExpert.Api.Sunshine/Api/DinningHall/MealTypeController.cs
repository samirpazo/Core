using System;
using System.Collections.Generic;
using System.Web.Http;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.Service;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;


namespace SunExpert.Api.Sunshine.Api.DinningHall
{
    [RoutePrefix("api/dinninghall/mealtype")]
    public class MealTypeController : BaseApiController
    {
        IDinningHallService _dinningHallService;
        public MealTypeController() => _dinningHallService = (IDinningHallService)(new DinningHallService());
        [HttpPost]
        [Route("save")]
        //   [Authorize]
        public IHttpActionResult Save([FromBody] MealType obj, int usr)
        {
            try
            {
                int MntID = _dinningHallService.MngMealTypeSave(obj, usr);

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
                DataTableAdapter menus = _dinningHallService.MngMealTypeByPagination(dtr);

                return Ok(menus);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("list")]
        //  [Authorize]
        public IHttpActionResult List()
        {
            try
            {
                List<MealTypeCE> menus = _dinningHallService.MngMealTypeList();

                return Ok(menus);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
