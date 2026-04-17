using System.Web.Http;
using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/tagsupervisor")]
    public class TagSupervisorController : BaseApiController
    {

        private IFreshProductionService _freshProductionService;

        public TagSupervisorController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }


        //[HttpPost]
        //[Route("list")]
        //public IHttpActionResult PrfTagSupervisor_Supervisor(int requestID)
        //{
        //    try
        //    {
        //        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
        //        if (usrCurrent == requestID)
        //        {
        //            List<PrfChamberCE> list = _freshProductionService.PrfChamber_L();
        //            return Ok(list);
        //        }
        //        else
        //        {

        //            return BadRequest("Credenciales Incorrectas");
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        return BadRequest(ex.Message);
        //    }
        //}


    }
}