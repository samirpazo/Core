using System;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using Sunexpert.FreshProduction.Domain;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/LotProductionCalibrated")]
    public class LotProdCalibratedController : BaseApiController
    {
        #region Variables
        private IHttpActionResult status;
        private IFreshProductionService _freshproductionService;
        #endregion

        #region #region Contructor
        public LotProdCalibratedController(IFreshProductionService _freshproductionService)
        {
            this._freshproductionService = _freshproductionService;
        }
        #endregion

        #region Lot Production Calibrated - Pagination
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfLotProdCalibrated_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshproductionService.PrfLotProdCalibrated_P(dtr);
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

        #region Lot Production Calibrated - Grabar Armar Pallet

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfLotProdSupplyPallet_Save([FromBody] PrfLotProdSupplyPallet obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfLotProdSupplyPallet_Save(obj));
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

        #region Lot Production Calibrated - Search Pallet
        [HttpPost]
        [Route("GetPallet")]
        public IHttpActionResult PrfLotProdSupplyPallet_S([FromBody] PrfLotProdSupplyPalletCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLotProdSupplyPallet_S(obj));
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

        #region Lot Production Calibrated - Listar todos los Pallet enviados
        [HttpPost]
        [Route("GetPalletSend")]
        public IHttpActionResult PrfLotProdSupplyPalletSend_S([FromBody] PrfLotProdCalibratedFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLotProdSupplyPalletSend_S(obj));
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

        #region Lot Production Calibrated - Listar todos los Pallet enviadosM
        [HttpPost]
        [Route("GetPalletSendM")]
        public IHttpActionResult PrfLotProdSupplyPalletSendM_S([FromBody] PrfLotProdCalibratedFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLotProdSupplyPalletSendM_S(obj));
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

        #region Lot Production Calibrated - Cargar definicion de Pallet
        [HttpPost]
        [Route("GetPalletDed")]
        public IHttpActionResult PrfLotProdSupplyPalletDed_S(int PrsID, byte TypeCrop, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLotProdSupplyPalletDed_S(PrsID, TypeCrop));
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

        #region Lot Production Calibrated - enviar Pallet
        [HttpPost]
        [Route("send")]
        public IHttpActionResult PrfLotProdSupplyPallet_Send(PrfLotProdSupplyPalletArmedCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfLotProdSupplyPallet_Send(obj));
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

        #region Lot Production Calibrated - Tranferir Pallet
        [HttpPost]
        [Route("transfer")]
        public IHttpActionResult PrfLotProdSupplyPalletTransfer_I(PrfLotProdSupplyPalletTransfer obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfLotProdSupplyPalletTransfer_I(obj));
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

        #region Lot Production Calibrated Supply - Iniciar Calibrado

        [HttpPost]
        [Route("initialCalibrated")]
        public IHttpActionResult PrfLotProdCalibratedSupply_Save([FromBody] PrfLotProdCalibratedSupply obj,
                                                                       int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfLotProdCalibratedSupply_Save(obj));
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

        #region Lot Production Calibrated -Listar Parihuelas abastecidas
        [HttpPost]
        [Route("GetPalletSupply")]
        public IHttpActionResult PrfLotProdCalibratedSupply_S(byte TypeShip, int? RcfID, int? TrnID, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLotProdCalibratedSupply_S(TypeShip, RcfID, TrnID));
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

        #region Lot Production Calibrated Supply - Pagination
        [HttpPost]
        [Route("paginationSupply")]
        public IHttpActionResult PrfLotProdCalibratedSupply_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshproductionService.PrfLotProdCalibratedSupply_P(dtr);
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

        #region Lot Production Calibrated - Paginated para Imprimir QR
        [HttpPost]
        [Route("paginationPrintQR")]
        public IHttpActionResult PrfLotProdCalibratedPrintQR_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshproductionService.PrfLotProdCalibratedPrintQR_P(dtr);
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

        #region Lot Production Calibrated - Buscar Detalle de Parihuela para imprimir QR
        [HttpPost]
        [Route("GetDetailQR")]
        public IHttpActionResult PrfLotProdCalibratedDetailPrintQR_S(int LlpID, int requestID)
        {
            try
            {
                if (LlpID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLotProdCalibratedDetailPrintQR_S(LlpID));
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

        #region Lot Production Calibrated - Cerrar Lote Calibrado
        [HttpPost]
        [Route("closeLot")]
        public IHttpActionResult PrfLotProdCalibrated_Close(PrfLotProdSupplyPallet obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfLotProdCalibrated_Close(obj));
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

        #region Lot Production Calibrated - Anular Parihuela
        [HttpPost]
        [Route("anulateParihuela")]
        public IHttpActionResult PrfLotProdCalibrated_AnulatePal(PrfLotProdCalibratedSupply obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_freshproductionService.PrfLotProdCalibrated_AnulatePal(obj));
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


        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Calibrado
        [HttpPost]
        [Route("GetKgCalibrated")]
        public IHttpActionResult PrfLotProdCalibratedKG_L([FromBody] PrfLotProdCalibratedFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLotProdCalibratedKG_L(obj));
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

        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Empaque
        [HttpPost]
        [Route("GetKgPacking")]
        public IHttpActionResult PrfLotProdPackingKG_L([FromBody] PrfLotProdCalibratedFilter obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLotProdPackingKG_L(obj));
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

        #region Lot Production Calibrated - listar lotes de producción x certificacion pendientes 
        [HttpPost]
        [Route("paginationLPEarning")]
        public IHttpActionResult PrfLotProdEarningCertification_P([FromBody] DataTableRequest dtr,
                                                                             int requestID)
        {
            try
            {

                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshproductionService.PrfLotProdEarningCertification_P(dtr);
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

        #region Lot Production Calibrated - reportes all
        [HttpPost]
        [Route("getReportAllCalibrated")]
        public IHttpActionResult PrfLotProdCalibratedReportAll([FromBody] PrfLotProdCalibratedReportCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_freshproductionService.PrfLotProdCalibratedReportAll(obj));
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


        //REPORTE DE EXCEL
        [HttpPost]
        [Route("downloadCalibrateExcel")]
        public HttpResponseMessage PrfMachineCalibrateReportExcel(PrfMachineCalibrationReportCE obj)
        {
            try
            {
                DataTable dt = CrystalHelper.ConvertToDev(this._freshproductionService.PrfMachineCalibrateReport_List(obj));
                string fileName = "CONTROL DE INDICE DE MADUREZ DE LA FRUTA";
                string filter = "";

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


        //REPORTE DE PDF
        [HttpPost]
        [Route("downloadCalibratePDF")]
        public HttpResponseMessage PrfMachineCalibrateReportPdf(PrfMachineCalibrationReportCE obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                Stream st = null;

                dt = CrystalHelper.ConvertToDev(this._freshproductionService.PrfMachineCalibrateReport_List(obj));

                ReportDocument letter = new ReportDocument();
                letter.Load(this.CrystalDirectoryDev + "reporte_de_calibradoCul.rpt"); // archivo cristal
                DataSet ds = new DataSet();

                dt.TableName = "PrfConvMachineCalibrationReport_L;1"; // nombre del dataset
                ds.Tables.Add(dt);
                letter.SetDataSource(ds);

                letter.SetParameterValue("@DateBegin", obj.DateBegin);
                letter.SetParameterValue("@DateEnd", obj.DateEnd);
                letter.SetParameterValue("@TrnID", obj.TrnID);




                st = CrystalHelper.ReportDocumentToStream(letter);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "LetterTemperature"
                };
                resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                return resp;


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        //REPORTE DE PDF  
        [HttpPost]
        [Route("reportCalibratePDF")]
        public HttpResponseMessage PrfCalibrateReportPdf(PrfReportCalibratePDF obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                Stream st = null;


                dt = this._freshproductionService.PrfCalibrateReportPdf(obj);

                ReportDocument letter = new ReportDocument();
                //letter.Load("C:\\Users\\jpazo\\source\\repos\\SUNEXPERT\\SunExpert.Report.Crystal\\Crystal\\" + obj.NameProc + ".rpt"); // archivo cristal
                letter.Load(this.CrystalDirectoryDev + obj.NameProc + ".rpt"); // archivo cristal
                DataSet ds = new DataSet();

                dt.TableName = obj.NameProc + ";1"; // nombre del sp
                ds.Tables.Add(dt);
                letter.SetDataSource(ds);

                letter.SetParameterValue("@DateBegin", obj.DateBegin);
                letter.SetParameterValue("@VrtID", obj.VrtID);
                letter.SetParameterValue("@TypeCrop", obj.TypeCrop);




                st = CrystalHelper.ReportDocumentToStream(letter);

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, "application/x-www-form-urlencoded").FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = obj.NameReport
                };
                resp.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                return resp;


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }



        #region Export Excel
        [HttpPost]
        [Route("exportExcelReport")]
        public HttpResponseMessage exportExcelReport(PrfLotProdCalibratedReportCE obj, int xFlag, string NameReport, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {

                    //REGISTRO DE SUCESOS DEL ÁREA DE SELECCIÓN Y CALIBRADO
                    if (xFlag == 1)
                    {
                        //dt = ConvertToDataTable.ToDataTable(obj.itemsCalibratedEventSelection);
                        dt = CrystalHelper.ConvertToDev(obj.itemsCalibratedEventSelection);
                    }

                    //REPORTE DESCARTE
                    if (xFlag == 2)
                    {
                        //dt = ConvertToDataTable.ToDataTable(obj.itemsDataDiscartDamageLot);
                        dt = CrystalHelper.ConvertToDev(obj.itemsDataDiscartDamageLot);
                    }

                    //REPORTE DE DESCARTE POR PROCEDENCIA
                    if (xFlag == 3)
                    {
                        dt = CrystalHelper.ConvertToDev(obj.itemsDataDiscartDamageLotDay);
                    }


                    //--REPORTE DE CALIBRES DIARIO POR PROCEDENCIA
                    if (xFlag == 4)
                    {
                        dt = CrystalHelper.ConvertToDev(obj.itemsCaliberDayOrigin);
                    }

                    //REPORTE DE CALIBRES POR LP -PRODUCTOR
                    if (xFlag == 5)
                    {
                        dt = CrystalHelper.ConvertToDev(obj.itemsPercentCalibratedLotProducer);
                    }


                    //REPORTE DE CALIBRES POR PRODUCTOR
                    if (xFlag == 6)
                    {
                        dt = CrystalHelper.ConvertToDev(obj.itemsPercentCalibratedProducer);
                    }




                    //if (xFlag == 1)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsProducer);
                    //}

                    //if (xFlag == 2)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsProducerOrigin);
                    //}

                    //if (xFlag == 3)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsProducerVariety);
                    //}

                    //if (xFlag == 4)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsProducerTypeCrop);
                    //}

                    //if (xFlag == 5)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsDiscartDamagePtje);
                    //}

                    //if (xFlag == 6)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsDiscartDamage);
                    //}

                    //if (xFlag == 7)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsDataDiscartDamageLot);
                    //}

                    //if (xFlag == 8)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsDataDiscartDamageLotDay);
                    //}

                    //if (xFlag == 9)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsDataDiscartDamageWeekly);
                    //}

                    //if (xFlag == 10)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsCalibrateProducerDay);
                    //}

                    //if (xFlag == 11)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsCalibrateProducerWeekly);
                    //}

                    //if (xFlag == 12)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsPercentCalibratedLotProducer);
                    //}

                    //if (xFlag == 13)
                    //{
                    //    dt = ConvertToDataTable.ToDataTable(obj.itemsPercentCalibratedProducer);
                    //}





                    fileName = NameReport;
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




        //#region Lot Production Calibrated - Buscar Lote Produccion por QR
        //[HttpPost]
        //[Route("getLotProd")]
        //public IHttpActionResult PrfLotProdCalibratedSupplyQR_P([FromBody] PrfLotProdCalibratedFilter obj, int requestID)
        //{
        //    try
        //    {
        //        if (obj != null && requestID > 0)
        //        {
        //            int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

        //            if (usrCurrent == requestID)
        //            {
        //                status = Ok(_freshproductionService.PrfLotProdCalibratedSupplyQR_S(obj));
        //            }
        //            else { status = BadRequest("Credenciales Incorrectas"); }


        //        }
        //        else { status = BadRequest("Credenciales Incorrectas"); }


        //        return status;
        //    }
        //    catch (Exception e)
        //    {
        //        return BadRequest(e.GetBaseException().Message);
        //    }
        //}
        //#endregion


        #region Obtener lotes para transferencia de Kilos
        [HttpPost]
        [Route("prflotprodsupplypalletsendtransfer")]
        public IHttpActionResult PrfLotProdSupplyPalletSend_Transfer(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_freshproductionService.PrfLotProdSupplyPalletSend_Transfer());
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
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion


        #region Obtener lotes para transferencia de Kilos viniendo de walmart
        [HttpPost]
        [Route("prflotprodsupplypalletsendtransferwalmart")]
        public IHttpActionResult PrfLotProdSupplyPalletSend_TransferWalmart(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        return Ok(_freshproductionService.PrfLotProdSupplyPalletSend_TransferWalmart());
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
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion

    }
}