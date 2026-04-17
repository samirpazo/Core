using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Newtonsoft.Json;
using SunExpert.General.Domain;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    public class DefinitionController : BaseApiController
    {
        IGeneralService _generalService;
        // GET: Definition
        public DefinitionController(IGeneralService generalService)
        {
            _generalService = generalService;
        }
        #region GenDefinition
        [HttpPost]
        [Route("api/definition/pagination")]
        //[Authorize]
        public IHttpActionResult GenDefinitionByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenDefinitionByPagination(dtr);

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
        [Route("api/definition/save")]
        public IHttpActionResult Save([FromBody] GenDefinition def, int requestID)
        {
            try
            {
                if (def != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (def.DefID > 0)
                            def = _generalService.GenDefinitionUpdate(def, requestID);
                        else
                            def = _generalService.GenDefinitionInsert(def, requestID);

                        return Ok(def);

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
        [Route("api/definition/list")]
        public IHttpActionResult GenDefinitionList(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<GenDefinition> list = _generalService.GenDefinitionList();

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
                return BadRequest(e.GetBaseException().Message);
            }


        }
        #endregion

        #region GenDefinitionDetail
        [HttpPost]
        [Route("api/definitiondetail/pagination")]
        //[Authorize]
        public IHttpActionResult GenDefinitionDetailByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                var d = JsonConvert.SerializeObject(dtr.filter);

                GenDefinitionDetailCE ded = JsonConvert.DeserializeObject<GenDefinitionDetailCE>(d);

                if (dtr != null && ded.DefID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenDefinitionDetailByPagination(dtr, ded);
                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                return Ok(new DataTableAdapter(0, new List<GenDefinitionDetailCE>(), 0));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("api/definitiondetail/save")]
        public IHttpActionResult SaveDetail([FromBody] GenDefinitionDetail ded, int requestID)
        {
            try
            {
                if (ded != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (ded.DedID > 0)
                            ded = _generalService.GenDefinitionDetailUpdate(ded, requestID);
                        else
                            ded = _generalService.GenDefinitionDetailInsert(ded, requestID);

                        return Ok(ded);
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
        [Route("api/definition/definitiongroup")]
        public IHttpActionResult SaveDetail(int defID, int dgrID, int requestID)
        {
            try
            {
                if (defID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var ded = new GenDefinitionDetailCE();
                        ded.DefID = defID;
                        ded.DgrID = dgrID;
                        List<GenDefinitionDetailCE> list = _generalService.GenDefinitionDetailCEByGroup(ded);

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
                return BadRequest(e.GetBaseException().Message);
            }

        }
        #endregion
    }
}