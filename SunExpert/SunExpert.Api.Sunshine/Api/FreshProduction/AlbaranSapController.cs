using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Data;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/albaransap")]
    public class AlbaranSapController : BaseApiController
    {
        private IHttpActionResult status;
        private IFreshProductionService _freshProductionService;
        private ISecurityService _securityService;
        public AlbaranSapController(IFreshProductionService _freshProductionService, ISecurityService _securityService)
        {
            this._freshProductionService = _freshProductionService;
            this._securityService = _securityService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfAlbaranSap_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshProductionService.PrfAlbaranSap_P(dtr);
                        status = Ok(dta);
                    }
                    else
                        status = BadRequest("Credenciales Incorrectas");
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
            return status;
        }

        [HttpPost]
        [Route("Save")]
        public IHttpActionResult Save([FromBody] PrfAlbaranSap obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshProductionService.PrfAlbaranSap_I(obj));
                    }
                    else { status = BadRequest("Credenciales Incorrectas"); }

                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("GetAlbaran")]
        public IHttpActionResult PrfAlbaran_S([FromBody] PrfAlbaranFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_freshProductionService.PrfAlbaranSap_S(obj));
                    }
                    else { status = BadRequest("Credenciales Incorrectas"); }
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("GetCaliber")]
        public IHttpActionResult PrfAlbaranCaliberSap_S([FromBody] PrfAlbaranFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_freshProductionService.PrfAlbaranCaliberSap_S(obj));
                    }
                    else { status = BadRequest("Credenciales Incorrectas"); }
                }
                else { status = BadRequest("Credenciales Incorrectas"); }


                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        #region Subida a SAP
        [HttpPost]
        [Route("loadsapalbaran")]
        public IHttpActionResult LoadSAPAlbaran([FromBody] PrfAlbaranSapLotCE alb, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });
                if (alb != null && userSAP != null && requestID > 0)
                {
                    _freshProductionService.LoadSAPAlbaranSap(userSAP, alb);
                    return Ok();
                }
                else
                {
                    return BadRequest("Usuario Invalido");
                }
            }
            catch (Exception e)
            {

                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("loadsapalbaranServiceLayer")]
        public async Task<IHttpActionResult> LoadSAPAlbaranServiceLayer([FromBody] PrfAlbaranSapLotCE alb, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });
                if (alb != null && userSAP != null && requestID > 0)
                {
                    bool result = await  _freshProductionService.LoadSAPAlbaranServiceLayer(userSAP, alb);
                    return Ok();
                }
                else
                {
                    return BadRequest("Usuario Invalido");
                }
            }
            catch (Exception e)
            {

                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        [HttpPost]
        [Route("AnulateSapAlbaran")]
        public IHttpActionResult PrfAlbaranSapAnulate(PrfAlbaranSap obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_freshProductionService.PrfAlbaranSapAnulate_U(obj));
                }
                else
                    status = BadRequest("Credenciales Incorrectas");

                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #region Reporte Excel
        [HttpPost]
        [Route("excel")]
        public HttpResponseMessage PrfAlbaranExcel([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                DataTable dt = null;

                string fileName = "";
                string filter = "";

                if (dtr != null && requestID > 0)
                {
                    dt = _freshProductionService.PrfAlbaranSap_R(dtr);
                    PrfAlbaranFilter obj = dtr.GetFilter<PrfAlbaranFilter>();
                    fileName = "Listado de ALBARAN SAP";
                    filter = "Lista de ALBARAN SAP en fecha:" + obj.cDateInitial.ToString() + " - " + obj.cDateFin.ToString();
                }
                else
                {
                    dt = new DataTable();
                }
                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }
        #endregion

        //#region Leyner Reporte Excel SAP
        //[HttpPost]
        //[Route("excel")]
        //public HttpResponseMessage PrfAlbaranExcel([FromBody] DataTableRequest dtr, int requestID)
        //{
        //    try
        //    {
        //        DataTable dt = null;

        //        string fileName = "";
        //        string filter = "";

        //        if (dtr != null && requestID > 0)
        //        {
        //            dt = _freshProductionService.PrfAlbaran_R(dtr);
        //            PrfAlbaranFilter obj = dtr.GetFilter<PrfAlbaranFilter>();
        //            fileName = "Listado de ALBARAN SAP";
        //            filter = "Lista de ALBARAN SAP en fecha:" + obj.cDateInitial.ToString() + " - " + obj.cDateFin.ToString();
        //        }
        //        else
        //        {
        //            dt = new DataTable();
        //        }
        //        var resp = new HttpResponseMessage()
        //        {
        //            Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
        //        };
        //        resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        //        return resp;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex.GetBaseException();
        //    }
        //}
        //#endregion
        [HttpPost]
        [Route("verifSap")]
        public IHttpActionResult PrfAlbaranSap_verifSap(PrfAlbaranSap obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_freshProductionService.PrfAlbaranSap_verifSap(obj));
                }
                else
                    status = BadRequest("Credenciales Incorrectas");

                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
