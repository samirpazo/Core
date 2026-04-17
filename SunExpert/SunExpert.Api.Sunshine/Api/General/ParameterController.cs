using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web;
using System.Web.Http;
using SunExpert.General.Domain;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Domain;
using SunExpert.Helper.Plugin;
using SunExpert.Helper.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    public class ParameterController : BaseApiController
    {
        // GET: Parameter        
        IGeneralService _generalService;
        public ParameterController(IGeneralService generalService, IGenParameterSystemService parameterService) : base(parameterService)
        {
            _generalService = generalService;
        }
        [HttpPost]
        [Route("api/parameter/pagination")]
        //  [Authorize]
        public IHttpActionResult GenParameterByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenParameterByPagination(dtr);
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
        [HttpPost]
        [Route("api/parameter/save")]
        public IHttpActionResult Save([FromBody] GenParameter prm, int requestID)
        {
            try
            {
                if (prm != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (prm.PrmID > 0)
                        {
                            prm = _generalService.GenParameterUpdate(prm, requestID);
                            ReloadParameterDev();
                        }
                        else
                            prm = _generalService.GenParameterInsert(prm, requestID);

                        return Ok(prm);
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
        [Route("api/parameter/list")]
        public IHttpActionResult GenParameter_List([FromBody] List<String> parameters, int requestID)
        {
            try
            {
                if (parameters != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<Object> prm = new List<Object>();
                        PropertyDescriptorCollection props = TypeDescriptor.GetProperties(typeof(ParameterSystemCE));
                        foreach (PropertyDescriptor p in props)
                        {
                            if (parameters.Find(x => p.Name == x.ToString()) != null)
                            {
                                prm.Add(p.GetValue(this.ParameterDev));
                            }
                        }
                        return Ok(prm);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }


        [HttpPost]
        [Route("api/parameter/search")]
        public IHttpActionResult GenParameter_Search([FromBody] GenParameterFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        GenParameterCE prm = new GenParameterCE();
                        prm = _generalService.GenParameter_Search(obj);

                        return Ok(prm);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }


        #region Obtener parametros en lista por nombre
        [HttpPost]
        [Route("api/parameter/searchlist")]
        public IHttpActionResult GenParameter_SearchList(string parameters, int requestID)
        {
            try
            {
                if (parameters != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_generalService.GenParameter_SearchList(parameters));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion


        [HttpPost]
        [Route("api/parameter/listoptions")]
        public IHttpActionResult GenParameter_Listoptions([FromBody] GenParameterCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_generalService.GenParameter_Listoptions(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}