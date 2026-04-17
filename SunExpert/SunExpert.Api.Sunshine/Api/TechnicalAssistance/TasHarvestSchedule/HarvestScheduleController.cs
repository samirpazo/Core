using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/HarvestSchedule")]
    public class HarvestScheduleController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;
        // GET: TasHarvestSchedule
        public HarvestScheduleController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasHarvestSchedulePagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasHarvestSchedule_P(dtr);
                        return Ok(dta);
                    }
                    else return BadRequest("Credeciales incorrectas");
                }
                else
                    return BadRequest("Credeciales incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasHarvestSchedule_Save(TasHarvestSchedule obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _technicalAssistanceService.TasHarvestSchedule_Save(obj);
                    return Ok();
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
        [Route("materialSearchByHvs")]
        public IHttpActionResult TasMaterialS(int GfrID)
        {
            try
            {
                List<TasMaterialCE> tm = _technicalAssistanceService.TasMaterialS(GfrID);
                return Ok(tm);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        #region HarvestShedule - Listar Vehiculos segun configuracion
        [HttpPost]
        [Route("listTransport")]
        public IHttpActionResult Transport_List(string search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasTransportCE> dta = _technicalAssistanceService.Transport_List();
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        #endregion

        [HttpPost]
        [Route("transportSearchByHvs")]
        public IHttpActionResult TasTransportS(int HvsID)
        {
            try
            {
                List<TasTransportCE> tm = _technicalAssistanceService.TasTransportS(HvsID);
                return Ok(tm);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("genForemanSearchByHvs")]
        public IHttpActionResult TasGenForemanS(int HvsID)
        {
            try
            {
                List<TasGenForemanCE> tgf = _technicalAssistanceService.TasGenForemanS(HvsID);
                return Ok(tgf);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("listProducer")]
        public IHttpActionResult Producer_List(int FagID, string search, int requestID)
        {

            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasProducerCE> dta = _technicalAssistanceService.Producer_List(FagID, search);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
        [HttpPost]
        [Route("listAgriculturalFarm")]
        public IHttpActionResult AgriculturalFarm_List(int PrdID, string Search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasAgriculturalFarmCE> dta = _technicalAssistanceService.AgriculturalFarm_List(PrdID, Search);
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
        [HttpPost]
        [Route("listLote")]
        public IHttpActionResult FarmLot_List(int PrdID, int FagID, int indicador, string Search, int FkFltID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasFarmLotCE> dta = _technicalAssistanceService.FarmLot_List(PrdID, FagID, indicador, Search, FkFltID);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [Route("listVariaty")]
        public IHttpActionResult Variety_List(int? TypeCultive, string Search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasVarietyCE> dta = _technicalAssistanceService.Variety_List(TypeCultive, Search);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [Route("listSupervice")]
        public IHttpActionResult Supervice_List(int SpvId, string Search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasAsignmentSuperviceForemanCE> dta = _technicalAssistanceService.Supervice_List(SpvId, Search);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [Route("listForeman")]
        public IHttpActionResult Foreman_list(int FrmId, string Search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasAsignmentSuperviceForemanDetailCE> dta = _technicalAssistanceService.Foreman_list(FrmId, Search);
                    return Ok(dta);

                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [Route("materialxcultive")]
        public IHttpActionResult TasMaterialCultive(int Cultive)
        {
            try
            {
                List<TasMaterialCE> tm = _technicalAssistanceService.TasMaterialCultive(Cultive);
                return Ok(tm);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("uploadFileName")]
        public IHttpActionResult UploadFileName(int? HvsID, string HvsAttach, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _technicalAssistanceService.UploadFileName(HvsID, HvsAttach, requestID);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }




        #region Actualizar de estado borrador a creado en grupo para programaciones de cultivo
        [HttpPost]
        [Route("groupcreate")]
        public IHttpActionResult TasHarvestSchedule_GroupCreate(int HvsID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _technicalAssistanceService.TasHarvestSchedule_GroupCreate(HvsID);
                    return Ok();

                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Encargado de Reporte en excel
        //inicio ingrid
        [HttpPost]
        [Route("reportExcel")]
        //  [Authorize]
        public HttpResponseMessage ReportExcel(DataTableRequest cmp, int requestID)
        {

            DataTable table = null;
            string fileName = "";
            string filter = "";

            if (cmp != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    table = _technicalAssistanceService.TasHarvestScheduleReportExcel(cmp);
                    fileName = "Programación de cosecha";
                    filter = "";

                }
            }
            else
            {
                table = new DataTable();
            }
            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(table, fileName, filter).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;
        }
        //fin ingrid
        #endregion

    }
}