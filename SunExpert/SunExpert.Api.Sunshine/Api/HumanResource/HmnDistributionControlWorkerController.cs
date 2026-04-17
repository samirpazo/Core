using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnDistributionControlWorker")]
    public class HmnDistributionControlWorkerController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public HmnDistributionControlWorkerController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }


        #region Paginacion
            [HttpPost]
            [Route("pagination")]
            public IHttpActionResult HmnDistributionControlWorker_P([FromBody] DataTableRequest dtr, int requestID)
            {
                try
                {
                    if (dtr != null && requestID > 0)
                    {
                        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                        if (usrCurrent == requestID)
                        {

                            DataTableAdapter dta = _humanresourceService.HmnDistributionControlWorker_P(dtr);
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
            #endregion

        #region Guardar
            [HttpPost]
            [Route("save")]
            public IHttpActionResult HmnDistributionControlWorker_S(HmnDistributionControlWorker obj, int requestID)
            {
                try
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        _humanresourceService.HmnDistributionControlWorker_S(obj);
                        return Ok();
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }
            }
        #endregion

        #region Guardar Masivo
        [HttpPost]
        [Route("saveMassive")]
        public IHttpActionResult HmnDistributionControlWorker_SM(List<HmnDistributionControlWorker> obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _humanresourceService.HmnDistributionControlWorker_SM(obj);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion
    }

}
