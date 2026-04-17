using System;
using System.Web.Http;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.Service;
using SunExpert.DinningHall.ServiceInterface;
using SunExpert.Helper.Plugin;


namespace SunExpert.Api.Sunshine.Api.DinningHall
{
    [RoutePrefix("api/dinninghall/menutype")]
    [Authorize]
    public class MenuTypeController : BaseApiController
    {
        IDinningHallService _generalService;

        // GET: Definition
        public MenuTypeController() => _generalService = (IDinningHallService)(new DinningHallService());
        [HttpPost]
        [Route("save")]
        //  
        public IHttpActionResult Save([FromBody] MenuType obj, int usr)
        {
            try
            {
                int MntID = _generalService.MngMenuTypeSave(obj, usr);

                return Ok(MntID);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult Pagination(Helper.Plugin.DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter menus = _generalService.MngMenuTypeByPagination(dtr);

                return Ok(menus);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("List")]
        public IHttpActionResult List()
        {
            try
            {


                return Ok(_generalService.MngMenuTypeList());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


    }
}
