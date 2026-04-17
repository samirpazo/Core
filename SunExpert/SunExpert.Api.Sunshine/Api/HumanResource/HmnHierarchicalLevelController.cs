using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/hmnhierarchicallevel")]
    public class HmnHierarchicalLevelController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public HmnHierarchicalLevelController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        #region save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult HmnHierarchicalLevel_S([FromBody] HmnHierarchicalLevel obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj.UsrCreateID = requestID;
                        obj = _humanresourceService.HmnHierarchicalLevel_S(obj);

                        return Ok(obj);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
        #endregion

        #region paginate
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult HmnHierarchicalLevel_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _humanresourceService.HmnHierarchicalLevel_P(dtr);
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

        #region list
        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnHierarchicalLevel_L([FromUri]int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        List<HmnHierarchicalLevelCE> list = _humanresourceService.HmnHierarchicalLevel_L();
                        return Ok(list);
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
    }
}