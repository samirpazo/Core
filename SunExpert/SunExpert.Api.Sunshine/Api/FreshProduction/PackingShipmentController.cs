using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/PackingShipment")]
    public class PackingShipmentController : BaseApiController
    {
        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshproductionService;
        #endregion

        #region #region Contructor
        public PackingShipmentController(IFreshProductionService _freshproductionService)
        {
            this._freshproductionService = _freshproductionService;

        }
        #endregion

        #region Packing Shipment - Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfPackingShipment_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshproductionService.PrfPackingShipment_P(dtr);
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

        #region Packing Shipment - Save

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfPackingShipment_Save([FromBody] PrfPalletPrePacking obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfPackingShipment_Save(obj));
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }
        #endregion


        #region update prepackingdetail
        [HttpPost]
        [Route("updateprepackingdetail")]
        public IHttpActionResult PrfPalletPrePackingDetail_U(PrfPalletPrePackingDetailCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfPalletPrePackingDetail_U(obj));
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion


        #region Generar excel de reporte de PrePacking
        [HttpPost]
        [Route("downloadExcelReportPrePacking")]
        public HttpResponseMessage PrfPackingPrePackingReportExcel_R(List<PrfPackingPreGeneratedCE> obj, int requestID)
        {
            try
            {
                var newObj = obj.Select(x => new PrfPackingPreGeneratedReportCE
                {
                    Calibre = x.TypeCaliberName,
                    Fruta_x_Caja = x.PltFruitxBoxe,
                    Tipo_Empacado = x.TypePresentationPackingName,
                    Cultivo = x.TypeCultiveName,
                    Fecha = x.PltDate.Value.ToString("dd/MM/yyyy"),

                    Order_ID = x.OrdID,
                    Tipo_Cultivo = x.TypeCropName,
                    Calidad = x.TypeQualityPalletName,
                    Semana = x.PltWeek,
                    //Peso_Caja = x.PltWeightBoxe,
                    Turno = x.TypeTurnName,
                    Tipo_Caja = x.ItemName,
                    Cantidad_Cajas = x.QuantityBoxes.Value,
                    //Zona = x.ZonName,//--cambio
                    Zona = x.TypeZonLocationName,//--
                    //Pallet = x.PltID,
                    Pallet = x.PltCorrelative,
                    //Lote = x.RcfID,//cambio samir
                    Lote = x.RcfCode,

                    Cliente = x.CardName,
                    Variedad = x.VrtName,
                    Peso_Pallet = x.WeightNet,
                    N_Embarque = x.PppNumberShipment,
                    N_Container = x.PlsNumberContainer,
                    Fecha_Tratamiento = x.TnkDate,

                }).ToList();

                DataTable dt = new DataTable();
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    dt = CrystalHelper.ConvertToDev(newObj);

                    fileName = "Pre-Packing";
                    filter = "";
                }


                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception e)
            {
                throw e.GetBaseException();

            }
        }
        #endregion


        #region Packing - GeneratedPrePacking Senasa PDF
        [HttpPost]
        [Route("generatedPrePackingSenasa")]
        public IHttpActionResult PrfPackingPreSenasaGenerated_R(PrfPackingPreSenasaGeneratedCE obj, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<PrfSenasa41CE> list = _freshproductionService.PrfPackingPreSenasaGenerated_R(obj);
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


        #region - Generar Pdf de reporte de senasa
        [HttpPost]
        [Route("downloadPdfReportSenasa")]
        public HttpResponseMessage PrfPackingPreSenasaReportExcel_R(PrfPackingPreSenasaGeneratedCE obj, int requestID)
        {
            try
            {
                List<PrfSenasa41CE> dt = this._freshproductionService.PrfPackingPreSenasaGenerated_R(obj);

                ReportDocument report = new ReportDocument();

                report.Load(CrystalDirectoryDev + "PRF_RPT_SENASA41.rpt");
                //report.SetParameterValue("@OrdID", "2110000309");
                //report.SetParameterValue("@NumberShipment", "23");
                DataSet ds = new DataSet();
                DataTable dtSen = CrystalHelper.ConvertToDev(dt);

                dtSen.TableName = "PRF_RPT_SENASA41;1";
                ds.Tables.Add(dtSen);
                report.SetDataSource(ds);



                Stream st = CrystalHelper.ReportDocumentToStream(report);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "Reporte Senasa 4.1"
                };
                resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                return resp;


            }
            catch (Exception e)
            {
                throw e.GetBaseException();

            }
        }
        #endregion



        #region PACKING LIS
        #region Packing List - Paginacion
        [HttpPost]
        [Route("paginationPackingList")]
        public IHttpActionResult PrfPackingList_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshproductionService.PrfPackingList_P(dtr);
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
        [Route("updateDocStatus")]
        public IHttpActionResult PrfPackingList_U_DocStatus(PrfPalletPrePackingCE obj, int requestID)
        {
            try
            {

                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    _freshproductionService.PrfPackingList_U_DocStatus(obj);

                    status = Ok();
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);

            }
        }
        #endregion

        #region Packing - GeneratedPrePacking
        [HttpPost]
        [Route("getPrePacking")]
        public IHttpActionResult PrfPackingPreGenerated_R(int PckID, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<PrfPackingPreGeneratedCE> list = _freshproductionService.PrfPackingPreGenerated_R(PckID);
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

        [HttpPost]
        [Route("updateord")]
        public IHttpActionResult PrfPacking_UOrdID(int PckID, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _freshproductionService.PrfPacking_UOrdID(PckID, requestID);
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

        #region Packing List - Update Position Pallet

        [HttpPost]
        [Route("updatePositionPallet")]
        public IHttpActionResult PrfPackingListPosition_U([FromBody] PrfPalletPrePackingDetail obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfPackingListPosition_U(obj));
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }
        [HttpPost]
        [Route("updatePositionPalletMassive")]
        public IHttpActionResult PrfPackingListPositionMassive_U([FromBody] List<PrfPalletPrePackingDetail> obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfPackingListPositionMassive_U(obj));
                }
                else { status = BadRequest("Credenciales Incorrectas"); }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }


        }
        #endregion

        #region Packing - trazabilidad pallet
        [HttpPost]
        [Route("GetTraceabilityPalelt")]
        public IHttpActionResult PrfPackingTraceability_S(int PltID, int requestID)
        {
            try
            {

                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        PrfTraceabilityEuropaCE list = _freshproductionService.PrfPackingTraceability_S(PltID);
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
        #endregion

        #region Packing getPrePackingList
        [HttpPost]
        [Route("getPrePackingList")]
        public IHttpActionResult getPrePackingList(PrfPackingShipmentCE filter, int RequestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    var dta = _freshproductionService.getPrePackingList(filter);
                    return Ok(dta);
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