using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.FreshProduction.Service.Functions;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/ReceptionFresh")]
    public class ReceptionFreshController : BaseApiController
    {
        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshproductionService;
        #endregion

        #region #region Contructor
        public ReceptionFreshController(IFreshProductionService _freshproductionService)
        {
            this._freshproductionService = _freshproductionService;
        }
        #endregion





        #region Reception Fresh

        #region Reception Fresh - Pagination
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasReceptionFresh_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshproductionService.PrfReceptionFresh_P(dtr);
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

        #region Reception Fresh - Save
        [HttpPost]
        [Route("SaveReception")]
        public IHttpActionResult Save([FromBody] PrfReceptionFresh obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfReceptionFresh_I(obj));

                    }
                    else { status = BadRequest("Credenciales Incorrectas"); }

                }
                else { status = BadRequest("No se puede realizar la operación"); }

                return status;

            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Reception Fresh - Gang

        [HttpPost]
        [Route("GetGang")]
        public IHttpActionResult TasReceptionFreshGang_S([FromBody] PrfReceptionFreshGangCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_freshproductionService.PrfReceptionFreshGang_S(obj));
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

        #region Reception Fresh Transport
        [HttpPost]
        [Route("GetTransport")]
        public IHttpActionResult PrfReceptionFreshTransport_S([FromBody] PrfReceptionFreshTransportCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfReceptionFreshTransport_S(obj));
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

        #region Reception Fresh - Driver
        [HttpPost]
        [Route("GetDriver")]
        public IHttpActionResult TasReceptionFreshDriver_S(string AdvPlaqueVehicle, int requestID)
        {
            try
            {
                PrfReceptionFreshDriverCE obj = new PrfReceptionFreshDriverCE();
                obj.AdvPlaqueVehicle = AdvPlaqueVehicle;

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<PrfReceptionFreshDriverCE> list = _freshproductionService.PrfReceptionFreshDriver_S(obj);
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

        #endregion

        #region Reception Fresh - Transfer
        [HttpPost]
        [Route("TranferLPFresh")]
        public IHttpActionResult TasReceptionFresh_Transfer(PrfReceptionFreshTransferCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_freshproductionService.TasReceptionFresh_Transfer(obj));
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

        #region Reporte de Pesado
        [HttpPost]
        [Route("GetReportHeavy")]
        public IHttpActionResult PrfReceptionFreshHeavy_R([FromBody] PrfReceptionFreshFilter obj, int requestID)
        {
            try
            {

                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfReceptionFreshHeavy_R(obj));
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

        #region Export Excel
        [HttpPost]
        [Route("exportExcel")]
        public HttpResponseMessage ReportHeavy(List<PrfReceptionFreshHeavyCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {

                    dt = ConvertToDataTable.ToDataTable(obj);
                    fileName = "Report Pesado";
                    filter = "";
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


        #region Reception Fresh - Save Derive Frozen
        [HttpPost]
        [Route("saveDeriveFrozen")]
        public IHttpActionResult PrfReceptionFresh_DeriveFrozen([FromBody] PrfReceptionFreshDeriveFrozen obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfReceptionFresh_DeriveFrozen(obj));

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

        #region Reception Fresh - Otener guias que se han modificado

        [HttpPost]
        [Route("getAnalysisGuide")]
        public IHttpActionResult TasReceptionFreshAnalysisGuide_L([FromBody] PrfReceptionFreshFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_freshproductionService.TasReceptionFreshAnalysisGuide_L(obj));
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

        #region Habilitar o deshabilitar  RcfID

        [HttpPost]
        [Route("PrfEnabledRcfState")]
        public IHttpActionResult HabilitarLoteReceptionFresh([FromBody] PrfReceptionFreshFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        status = Ok(_freshproductionService.HabilitarLoteReceptionFresh(obj));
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


        #region Reception Fresh - List Cantidad de Kilos 
        [HttpPost]
        [Route("GetKgReception")]
        public IHttpActionResult PrfReceptionFreshKG_L([FromBody] PrfReceptionFreshFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfReceptionFreshKG_L(obj));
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

        #region Export Excel
        [HttpPost]
        [Route("exportExcelGuideAnalysis")]
        public HttpResponseMessage ReportExcelanalysisGuide(List<PrfReceptionFreshAnalysisGuideCE> obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {

                    dt = ConvertToDataTable.ToDataTable(obj);
                    fileName = "Report Guia de Cosecha";
                    filter = "";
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



        /***************** CONGELADO **********************/
        #region Reception - List Cantidad de Kilos 
        [HttpPost]
        [Route("GetKgReceptionFrozen")]
        public IHttpActionResult FrzReceptionKG_L([FromBody] PrfReceptionFreshFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.FrzReceptionKG_L(obj));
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
        [Route("syncLot")]
        public IHttpActionResult PrfReceptionFresh_syncLot([FromBody] PrfReceptionFreshCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj.UsrCreateID = requestID;
                        status = Ok(_freshproductionService.PrfReceptionFresh_syncLot(obj));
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
        [Route("excelPagination")]
        public HttpResponseMessage PrfReportPagination(List<PrfReceptionFreshCE> objList, int requestID)
        {
            try
            {
                DataTable finalTable = null;
                string fileName = "Reporte Recepcion Congelado";
                string filter = "";

                if (requestID > 0 && objList != null && objList.Count > 0)
                {
                    foreach (var obj in objList)
                    {
                        DataTable tempTable = _freshproductionService.PrfReportPagination(obj);

                        if (tempTable != null)
                        {
                            if (finalTable == null)
                                finalTable = tempTable.Clone();

                            foreach (DataRow row in tempTable.Rows)
                                finalTable.ImportRow(row);
                        }
                    }
                }
                else
                {
                    finalTable = new DataTable();
                }

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(finalTable, fileName, filter).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }

        [HttpPost]
        [Route("generateCorrelative")]
        public IHttpActionResult GenerateCorrelative_S(PrfReceptionFreshCorrelative obj, int requestID)
        {
            try
            {
                if (requestID <= 0 || base.GetCurrentUserId(HttpContext.Current) != requestID)
                    return BadRequest("Credenciales Incorrectas");

                _freshproductionService.GenerateCorrelative_S(obj);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }

        #region Reception Frescos Leyner
        [HttpPost]
        [Route("listAsignmentPrice")]
        public IHttpActionResult PrfReceptionFresh_L([FromBody] PrfReceptionFreshFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfReceptionFresh_L(obj));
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

    }
}