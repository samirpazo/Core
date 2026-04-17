using System;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.SessionState;
using Newtonsoft.Json;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/albaron")]
    public class AlbaranController : BaseApiController
    {
        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshProductionService;
        private ISecurityService _securityService;
        #endregion

        #region Contructor

        public AlbaranController(IFreshProductionService _freshProductionService, ISecurityService _securityService)
        {
            this._freshProductionService = _freshProductionService;
            this._securityService = _securityService;

        }
        #endregion


        [HttpPost]
        [Route("loadsapalbaran")]
        public IHttpActionResult LoadSAPAlbaran([FromBody] PrfAlbaranLotCE alb, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });
                if (alb != null && userSAP != null && requestID > 0)
                {
                    _freshProductionService.LoadSAPAlbaran(userSAP, alb);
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
        [Route("loadsapalbaran_API")]
        public async Task<IHttpActionResult> LoadSAPAlbaran_API([FromBody] PrfAlbaranLotCE alb, int UssUserID, int requestID)
        {
            try
            {
                SecUserSAPCE userSAP = _securityService.SecUserSAPCEByUser(new SecUserSAPCE { UsrID = UssUserID });
                if (alb != null && requestID > 0)
                {
                    bool result = await _freshProductionService.LoadSAPAlbaranPrf_API(userSAP, alb);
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
        [Route("loadPrice")]
        public IHttpActionResult PrfAlbaran_LoadPrice(PrfPriceLoadFilter filter, int requestID)
        {
            try
            {
                if (filter != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_freshProductionService.PrfAlbaran_LoadPrice(filter));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {

                return BadRequest(e.GetBaseException().Message);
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
                    dt = _freshProductionService.PrfAlbaran_R(dtr);
                    PrfAlbaranFilter obj = dtr.GetFilter<PrfAlbaranFilter>();
                    fileName = "Listado de ALBARAN";
                    filter = "Lista de ALBARAN en fecha:" + obj.cDateInitial.ToString() + " - " + obj.cDateFin.ToString();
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

        #region Albaran - Pagination
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfAlbaran_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshProductionService.PrfAlbaran_P(dtr);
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
        #endregion

        #region Albaran - Save
        [HttpPost]
        [Route("Save")]
        public IHttpActionResult Save([FromBody] PrfAlbaran obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshProductionService.PrfAlbaran_I(obj));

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
        #endregion

        #region Albaran - Search Albaran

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

                        status = Ok(_freshProductionService.PrfAlbaran_S(obj));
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

        #endregion

        #region Albaran - Search Quality

        [HttpPost]
        [Route("GetQuality")]
        public IHttpActionResult PrfAlbaranQuality_S([FromBody] PrfAlbaranFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_freshProductionService.PrfAlbaranQuality_S(obj));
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

        #endregion

        #region Albaran - Search Gauge

        [HttpPost]
        [Route("GetCaliber")]
        public IHttpActionResult PrfAlbaranCaliber_S([FromBody] PrfAlbaranFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_freshProductionService.PrfAlbaranCaliber_S(obj));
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

        #endregion

        #region Albaran - Anular
        [HttpPost]
        [Route("AnulateAlbaran")]
        public IHttpActionResult PrfAlbaranAnulate(PrfAlbaran obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_freshProductionService.PrfAlbaranAnulate_U(obj));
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

        #endregion

        [HttpPost]
        [Route("verifSap")]
        public IHttpActionResult PrfAlbaran_verifSap(PrfAlbaran obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_freshProductionService.PrfAlbaran_verifSap(obj));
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

        #region Albaran - Search Gauge

        [HttpPost]
        [Route("GetCalibersap")]
        public IHttpActionResult PrfAlbaranCaliber_S_SAP([FromBody] PrfAlbaranFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_freshProductionService.PrfAlbaranCaliber_S_SAP(obj));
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

        #endregion

        [HttpPost]
        [Route("getDataPrfReceptionFresh")]
        public IHttpActionResult getDataPrfReceptionFresh_L(int RcfID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _freshProductionService.getDataPrfReceptionFresh_L(RcfID);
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
        [Route("getDataTasProducer")]
        public IHttpActionResult getDataTasProducer_L(string PrsDocumentNumber, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _freshProductionService.getDataTasProducer_L(PrsDocumentNumber);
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
        [Route("updatePrfReceptionFresh")]
        public IHttpActionResult updatePrfReceptionFresh_U(PrfReceptionFreshDataUpdate objAlbaran, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshProductionService.updatePrfReceptionFresh_U(objAlbaran));
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }
    }
}