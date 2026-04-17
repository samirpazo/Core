using SunExpert.FreshProduction.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    internal class HydroTreatmentController : BaseApiController
    {
        private readonly IFreshProductionService _freshProductionService;

        public HydroTreatmentController(IFreshProductionService freshProductionService)
        {
            _freshProductionService = freshProductionService;
        }

        #region Packing - Paginacion
        //[HttpPost]
        //[Route("pagination")]
        //public IHttpActionResult PrfPacking_P([FromBody] DataTableRequest dtr,
        //                                                                     int requestID)
        //{
        //    try
        //    {

        //        if (dtr != null && requestID > 0)
        //        {
        //            int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

        //            if (usrCurrent == requestID)
        //            {
        //                DataTableAdapter dta = _freshproductionService.PrfPacking_P(dtr);
        //                return Ok(dta);
        //            }
        //            else
        //                return BadRequest("Credenciales Incorrectas");
        //        }
        //        else
        //            return BadRequest("Credenciales Incorrectas");
        //    }
        //    catch (Exception e)
        //    {
        //        return BadRequest(e.Message);

        //    } 
        //}
        #endregion

        #region Packing - Save

        //[HttpPost]
        //[Route("save")]
        //public IHttpActionResult PrfPacking_Save([FromBody] PrfPacking obj,
        //                                                               int requestID)
        //{
        //    try
        //    {
        //        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

        //        if (usrCurrent == requestID)
        //        {
        //            return Ok(_freshproductionService.PrfPacking_Save(obj));
        //        }
        //        else { return BadRequest("Credenciales Incorrectas"); } 
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.GetBaseException().Message);
        //    } 
        //}
        #endregion
    }
}
