using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System.Data;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/ReceptionSurveillance")]
    public class ReceptionSurveillanceController : BaseApiController
    {

        #region Variables
        private IHttpActionResult status;
        private ITechnicalAssistanceService _technicalAssistanceService;
        #endregion

        #region #region Contructor
        public ReceptionSurveillanceController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        #endregion





        #region Reception Surveillance

        #region Reception Surveillance - Pagination
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasReceptionSurveillance_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        //TasReceptionSurveillanceFilter obj = dtr.GetFilter<TasReceptionSurveillanceFilter>();
                        //if (obj.cState == 2){obj.cState = 0;}
                        DataTableAdapter dta = _technicalAssistanceService.TasReceptionSurveillance_P(dtr);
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
        [Route("excel")]
        //  [Authorize]
        public HttpResponseMessage ReportReceive([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (dtr != null && requestID > 0)
                {
                    TasReceptionSurveillanceFilter obj = dtr.GetFilter<TasReceptionSurveillanceFilter>();
                    dt = _technicalAssistanceService.TasReceptionSurveillance_R(obj);
                    fileName = "Listado de Recepción Vigilancia";
                    filter = "Lista de Recepción Vigilancia en fecha:" + obj.cDateInitial.ToString() + " - " + obj.cDateFin.ToString();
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

        #region Reception Surveillance - Save
        [HttpPost]
        [Route("SaveReception")]
        public IHttpActionResult Save([FromBody] TasReceptionSurveillance obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_technicalAssistanceService.TasReceptionSurveillance_I(obj));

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

        #region Reception Surveillance - Gang

        [HttpPost]
        [Route("GetGang")]
        public IHttpActionResult TasReceptionSurveillanceGang_S([FromBody] TasReceptionSurveillanceGangCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_technicalAssistanceService.TasReceptionSurveillanceGang_S(obj));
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
        [Route("ListReceptionSurveillanceGang")]
        public IHttpActionResult ListReceptionSurveillanceGang(int HvsID, int requestID)
        {
            try
            {
                if (HvsID != 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_technicalAssistanceService.ListReceptionSurveillanceGang(HvsID));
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

        #region Reception Surveillance Transport
        [HttpPost]
        [Route("GetTransport")]
        public IHttpActionResult TasReceptionSurveillanceTransport_S([FromBody] TasReceptionSurveillanceTransportCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_technicalAssistanceService.TasReceptionSurveillanceTransport_S(obj));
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

        #region Reception Surveillance - Driver
        [HttpPost]
        [Route("GetDriver")]
        public IHttpActionResult TasReceptionSurveillanceDriver_S(string search, int requestID)
        {
            try
            {
                TasReceptionSurveillanceDriverCE obj = new TasReceptionSurveillanceDriverCE();
                //obj.AdvPlaqueVehicle = AdvPlaqueVehicle;

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<TasReceptionSurveillanceDriverCE> list = _technicalAssistanceService.TasReceptionSurveillanceDriver_S(obj);
                    status = Ok(list);
                }
                else
                    status = BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                status = BadRequest(e.GetBaseException().Message);
            }

            return status;

        }
        #endregion

        #region Surveillance - getCertGlobal
        [HttpPost]
        [Route("getCertGlobal")]
        public IHttpActionResult TasReceptionSurveillance_CertGlobal(int FltID, int requestID)
        {
            try
            {
                if (FltID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        bool hasCert = _technicalAssistanceService.TasReceptionSurveillance_CertGlobal(FltID);
                        status = Ok(hasCert);
                    }
                    else
                    {
                       status = Ok(false);
                    }
                }
                else { status = Ok(false); }
                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Surveillance - getCertRainForest
        [HttpPost]
        [Route("getCertRainForest")]
        public IHttpActionResult TasReceptionSurveillance_CertRainForest(int FltID, int requestID)
        {
            try
            {
                if (FltID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        bool hasCert = _technicalAssistanceService.TasReceptionSurveillance_CertRainForest(FltID);
                        status = Ok(hasCert);
                    }
                    else
                    {
                        status = Ok(false);
                    }
                }
                else { status = Ok(false); }
                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion
        #endregion

    }
}