using System;
using System.Web;
using System.Web.Http;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/gencompany")]
    public class GenCompanyController : BaseApiController
    {
        #region Constructor
        IGeneralService _generalService;
        public GenCompanyController(IGeneralService generalService)
        {
            _generalService = generalService;
        }
        #endregion

        #region Guardar
        [HttpPost]
        [Route("Save")]
        public IHttpActionResult GenCompany_Save(GenCompany obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _generalService.GenCompany_Save(obj);
                        return Ok();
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

        #region Paginación
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult GenCompany_P(DataTableRequest dt, int requestID)
        {
            try
            {
                if (dt != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _generalService.GenCompany_P(dt);
                        return Ok(dta);
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

        #region Buscar compañia por Ruc
        [HttpPost]
        [Route("searchbyruc")]
        public IHttpActionResult GenCompany_SearchByRuc(GenCompanyCE filter, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_generalService.GenCompany_SearchByRuc(filter));
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion
    }
}
