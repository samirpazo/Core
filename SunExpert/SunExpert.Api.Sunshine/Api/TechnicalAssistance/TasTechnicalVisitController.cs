using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/technicalVisit")]
    public class TasTechnicalVisitController : BaseApiController
    {
        private ITechnicalAssistanceService _technicalAssistanceService;
        public TasTechnicalVisitController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;

        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasTechnicalVisitPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _technicalAssistanceService.TasTechnicalVisit_P(dtr);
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
        [Route("calendar")]
        public IHttpActionResult TasTechnicalVisitPagination_LE([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        var dta = _technicalAssistanceService.TasTechnicalVisit_LE(dtr);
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
        [Route("paginationSNA")]
        public IHttpActionResult TasVisitSuppliesNotAllowed_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _technicalAssistanceService.TasVisitSuppliesNotAllowed_P(dtr);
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
        [Route("save")]
        public IHttpActionResult TasTechnicalVisit_Save(TasTechnicalVisit obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _technicalAssistanceService.TasTechnicalVisit_Save(obj);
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
        [Route("listtasarticletypevisita")]
        public IHttpActionResult TasArticleTypeVisita_List(int DedId, string Search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasArticleTypeVisitaCE> dta = _technicalAssistanceService.TasArticleTypeVisitavt_List(DedId, Search);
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
        public IHttpActionResult FarmLotCV_List(int Fundo, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasFarmLotCE> dta = _technicalAssistanceService.FarmLotCV_List(Fundo);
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
        [Route("listMateriales")]
        public IHttpActionResult TasMaterialV(int TvID)
        {
            try
            {
                List<TasVisitArticleCE> tm = _technicalAssistanceService.TasMaterialV(TvID);
                return Ok(tm);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("listdatoslote")]
        public IHttpActionResult TasQueryLotlV(int FarmLot)
        {
            try
            {
                List<TasQueryLoteCE> tm = _technicalAssistanceService.TasQueryLoteV(FarmLot);
                return Ok(tm);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("listdatossupervisor")]
        public IHttpActionResult TasGenPersonAdrresQueryCV(int NtpID)
        {
            try
            {
                //TasGenPersonAdressQueryCE
                List<TasGenPersonAdressQueryCE> tm = _technicalAssistanceService.TasGenPersonAdressQuery(NtpID);
                return Ok(tm);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("listadoInsumosNoPermitidos")]
        public IHttpActionResult TasListSuppliesNAllowXVisit_List(int TvID)
        {
            try
            {
                //TasGenPersonAdressQueryCE
                List<TasListSuppliesNAllowXVisitCE> tm = _technicalAssistanceService.TasListSuppliesNAllowXVisit_List(TvID);
                return Ok(tm);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("excel")]
        //  [Authorize]
        public HttpResponseMessage ReportExcelAtorize([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (dtr != null && requestID > 0)
                {
                    DataTableConverter converter = new DataTableConverter();
                    var listPag = ((List<TasTechnicalVisitCE>)_technicalAssistanceService.TasTechnicalVisit_P(dtr).data);

                    var list = listPag.Select(v => new TasTechnicalVisitExcelCE()
                    {
                        TvID = v.TvID,
                        TvDate = v.TvDate,
                        TvSupervisorName = v.TvSupervisorName,
                        PrdCardName = v.PrdCardName,
                        FltName = v.FltName,
                        TypeVisitName = v.TypeVisitName,
                        TypeCropName = v.TypeCropName,
                        TypeCultiveName = v.TypeCultiveName,
                        DaysToExpire = v.DaysToExpire,
                        FagName = v.FagName,
                        LastVisitDate = v.LastVisitDate,

                        NextVisitDay = v.NextVisitDay,
                        VrtName = v.VrtName,
                        FltID = v.FltID,
                        ZonName = v.ZonName,
                        SzoName = v.SzoName
                    }).ToList();
                    dt = converter.ToDataTable(list);
                    fileName = "Visitas Programadas";
                    //filter = "Reporte generado:" + DateTime.Now.ToString();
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
                return Request.CreateResponse(HttpStatusCode.NotFound, new HttpError(ex.Message));
            }
        }
    }

}