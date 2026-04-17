using System;
using System.Web;
using System.Web.Http;
using SunExpert.General.Domain;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    public class DefinitionGroupController : BaseApiController
    {
        // GET: DefinitionGroup
        IGeneralService _generalService;
        public DefinitionGroupController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        #region GenDefinitionGroup
        [HttpPost]
        [Route("api/definitiongroup/pagination")]

        public IHttpActionResult GenDefinitionGroupByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenDefinitionGroupByPagination(dtr);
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
                return BadRequest(e.GetBaseException().Message);
            }

        }

        [HttpPost]
        [Route("api/definitiongroup/save")]
        public IHttpActionResult Save([FromBody] GenDefinitionGroup dgr, int requestID)
        {
            try
            {
                if (dgr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (dgr.DgrID > 0)
                            dgr = _generalService.GenDefinitionGroupUpdate(dgr, requestID);
                        else
                            dgr = _generalService.GenDefinitionGroupInsert(dgr, requestID);

                        return Ok(dgr);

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

        #region GenDefinitionGroupDetail
        [HttpPost]
        [Route("api/definitiongroupdetail/insert")]
        public IHttpActionResult InsertDetail([FromBody] GenDefinitionGroupDetail dgr, int requestID)
        {
            try
            {
                if (dgr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {


                        dgr = _generalService.GenDefinitionGroupDetailInsert(dgr, requestID);

                        return Ok(dgr);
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
        [HttpPost]
        [Route("api/definitiongroupdetail/update")]
        public IHttpActionResult UpdateDetail([FromBody] GenDefinitionGroupDetail dgr, int requestID)
        {
            try
            {
                if (dgr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        dgr = _generalService.GenDefinitionGroupDetailUpdate(dgr, requestID);

                        return Ok(dgr);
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

    }
}