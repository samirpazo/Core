using CrystalDecisions.CrystalReports.Engine;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/Visit")]
    public class TasVisitController : BaseApiController
    {
        private readonly ITechnicalAssistanceService _atService;

        public TasVisitController(ITechnicalAssistanceService atService)
        {
            _atService = atService;
        }

        [HttpPost]
        [Route("save")]
        public async Task<IHttpActionResult> save([FromBody] TasVisit dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        await _atService.TasVisit_save(dtr);
                        return Ok(new
                        {
                            success = true,
                            VstID = dtr.VstID,
                            message = "Visita guardada correctamente"
                        });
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
        [Route("saveActivityCultural")]
        public async Task<IHttpActionResult> saveActivityCultural(TasVisitActivityCultural dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        await _atService.TasVisit_saveActivityCultural(dtr);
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
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("savePerformedActivities")]
        public async Task<IHttpActionResult> savePerformedActivities(TasVisitPerformedActivities dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        await _atService.TasVisit_savePerformedActivities(dtr);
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
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("saveApplication")]
        public async Task<IHttpActionResult> saveApplication([FromBody] TasVisitPerformedApplication dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        await _atService.TasVisit_saveApplication(dtr);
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
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("savePhenological")]
        public async Task<IHttpActionResult> savePhenological([FromBody] TasVisitStagePhenological dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        await _atService.TasVisit_savePhenological(dtr);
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
                return BadRequest(e.GetBaseException().Message);
            }
        }
        [HttpPost]
        [Route("savePhytosanitaryEvaluation")]
        public async Task<IHttpActionResult> savePhytosanitaryEvaluation([FromBody] TasVisitPhytosanitaryEvaluation dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        await _atService.TasVisit_savePhytosanitaryEvaluation(dtr);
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
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("saveRecomendationHead")]
        public async Task<IHttpActionResult> saveRecomendationHead([FromBody] TasVisitRecomendationHead dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        await _atService.TasVisit_saveRecomendationHead(dtr);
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
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("saveInstallationEvaluation")]
        public async Task<IHttpActionResult> saveInstallationEvaluation([FromBody] TasVisitInstallationEvaluation obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        await _atService.TasVisit_saveInstallationEvaluation(obj);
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
                return BadRequest(e.GetBaseException().Message);
            }
        }


        [HttpPost]
        [Route("saveRecomendationObs")]
        public async Task<IHttpActionResult> saveRecomendationObs([FromBody] TasVisitRecomendationObs obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        await _atService.TasVisit_saveRecomendationObs(obj);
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
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasVisitPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _atService.TasVisit_P(dtr);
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
        [Route("find")]
        public IHttpActionResult TasVisitFind(int VstID, int requestID)
        {
            try
            {
                if (VstID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        return Ok(_atService.TasVisit_S(VstID));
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
        [Route("paginationApplication")]
        public IHttpActionResult TasVisitPaginationAppication([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _atService.TasVisitApplication_P(dtr);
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
        [Route("paginationPhenological")]
        public IHttpActionResult TasVisitPaginationPhenological([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _atService.TasVisitPhenological_P(dtr);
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
        [Route("paginationPhytosanitaryEvaluation")]
        public IHttpActionResult TasVisitPaginationPhytosanitaryEvaluation([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _atService.TasVisitPhytosanitaryEvaluation_P(dtr);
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
        [Route("paginationActivityCultural")]
        public IHttpActionResult TasVisitPaginationActivityCultural(TasVisitCE vist, int requestID)
        {
            try
            {
                if (vist != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisitActivityCultural_P(vist);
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
        [Route("paginationRecomendationHead")]
        public IHttpActionResult TasVisitPaginationRecomendationHead([FromBody] DataTableRequest vist, int requestID)
        {
            try
            {
                if (vist != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisitRecomendationHead_P(vist);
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
        [Route("paginationPerformedActivities")]
        public IHttpActionResult TasVisitPaginationPerformedActivities([FromBody] DataTableRequest vist, int requestID)
        {
            try
            {
                if (vist != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisitPerformedActivities_P(vist);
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
        [Route("paginationRecomendationObs")]
        public IHttpActionResult TasVisitPaginationRecomendationObs([FromBody] DataTableRequest vist, int requestID)
        {
            try
            {
                if (vist != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisitRecomendationObs_P(vist);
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
        [Route("listVisitRecomendation")]
        public IHttpActionResult TasVisitRecomendation_L(TasVisitRecomendationHead vist, int requestID)
        {
            try
            {
                if (vist != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisitRecomendation_L(vist);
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
        [Route("listVisitProductApplication")]
        public IHttpActionResult TasVisitProductApplication_L(TasVisitPerformedApplication PerfApll, int requestID)
        {
            try
            {
                if (PerfApll != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisitProductApplication_L(PerfApll);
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
        [Route("listVisitInstallationEvaluation")]
        public IHttpActionResult TasVisitInstallationEvaluation_L(TasVisit visit, int requestID)
        {
            try
            {
                if (visit != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisitInstallationEvaluation_L(visit);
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
        [Route("getVisitFarmLot")]
        public IHttpActionResult TasVisitgetInfoVisitFarmLot(TasVisitCE visit, int requestID)
        {
            try
            {
                if (visit != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisitgetInfoVisitFarmLot(visit);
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
        [Route("reportAll")]
        public IHttpActionResult TasTechnicalSummaryReportAll(TasVisitCE visit, int requestID)
        {
            try
            {
                if (visit != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasTechnicalSummaryReportAll(visit);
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

        [HttpGet]
        [Route("listTasVisitPerformedActivitiesHistoricalReport")]
        public IHttpActionResult TasVisitPerformedActivitiesHistoricalReport(int FltID, int CmaID, int requestID)
            {
            try
            {
                if (FltID != 0 && CmaID != 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisitPerformedActivitiesHistoricalReport(FltID, CmaID);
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

        [HttpGet]
        [Route("listTasVisitPhytosanitaryEvaluationHistoricalReport")]
        public IHttpActionResult TasVisitPhytosanitaryEvaluationHistoricalReport(int FltID, int CmaID, int requestID)
        {
            try
            {
                if (FltID != 0 && CmaID != 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisitPhytosanitaryEvaluationHistoricalReport(FltID, CmaID);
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

        [HttpGet]
        [Route("listTasVisitRecomendationHistoricalReport")]
        public IHttpActionResult TasVisitRecomendationHistoricalReport(int FltID, int CmaID, int requestID)
        {
            try
            {
                if (FltID != 0 && CmaID != 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisitRecomendationHistoricalReport(FltID, CmaID);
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

        #region PDF Visita Leyner
        [HttpPost]
        [Route("TasVisit_ById")]
        public IHttpActionResult TasVisit_ById(TasVisitCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_atService.TasVisit_ById(obj));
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


        #region Pdf reporte tecnico
        [HttpPost]
        [Route("tecnicalreportpdf")]
        public HttpResponseMessage TAS_RPT_TECHNICAL_SUMMARY_REPORT([FromBody] TasVisitCE obj, int requestID)
        {
            try
            {
                DataTable dt = null;
                Stream st = null;
                if (obj != null && requestID > 0)
                {

                    List<TasPdfTechnicalSummaryCE> list = new List<TasPdfTechnicalSummaryCE>();
                    TasPdfTechnicalSummaryCE tecnicalsummary = new TasPdfTechnicalSummaryCE();
                    tecnicalsummary = _atService.TAS_RPT_TECHNICAL_SUMMARY_REPORT(obj);
                    list.Add(tecnicalsummary);
                    //dt = CrystalHelper.ConvertToDev();
                    dt = CrystalHelper.ConvertToDev(list);
                    ReportDocument report = new ReportDocument();
                    report.Load(CrystalDirectoryDev + "TasPdfTechnicalSummary.rpt");
                    DataSet ds = new DataSet();

                    dt.TableName = "TAS_RPT_TECHNICAL_SUMMARY_REPORT;1";
                    ds.Tables.Add(dt);

                    DataTable phytosanitaryApplications = _atService.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_APPLICATIONS(obj);
                    phytosanitaryApplications.TableName = "TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_APPLICATIONS;1";
                    ds.Tables.Add(phytosanitaryApplications);

                    DataTable recommendedApp = _atService.TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_APP(obj);
                    recommendedApp.TableName = "TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_APP;1";
                    ds.Tables.Add(recommendedApp);

                    DataTable recommendedActivity = _atService.TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_ACTIVITY(obj);
                    recommendedActivity.TableName = "TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_ACTIVITY;1";
                    ds.Tables.Add(recommendedActivity);

                    DataTable performedActivities = _atService.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PERFORMED_ACTIVITIES(obj);
                    performedActivities.TableName = "TAS_RPT_TECHNICAL_SUMMARY_REPORT_PERFORMED_ACTIVITIES;1";
                    ds.Tables.Add(performedActivities);

                    DataTable facilityevaluation = _atService.TAS_RPT_TECHNICAL_SUMMARY_REPORT_FACILITY_EVALUATION(obj);
                    facilityevaluation.TableName = "TAS_RPT_TECHNICAL_SUMMARY_REPORT_FACILITY_EVALUATION;1";
                    ds.Tables.Add(facilityevaluation);

                    report.SetDataSource(ds);

                    report.SetParameterValue("@BeginDate", obj.VstDate);
                    report.SetParameterValue("@FltID", obj.FltID);

                    st = CrystalHelper.ReportDocumentToStream(report);
                }

                if (st == null)
                {
                    st = new MemoryStream();
                }

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, MediaTypeNames.Application.Pdf).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Pdf);
                return resp;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
                return Request.CreateResponse(HttpStatusCode.BadRequest, "ocurrio un problema.");
                //return new HttpResponseException("");
            }
        }
        #endregion

        #region graficos de reporte tecnico
        [HttpPost]
        [Route("graphvisit")]
        public IHttpActionResult TasVisitGraph(TasVisitCE visit, int requestID)
        {
            try
            {
                if (visit != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHENOLOGICAL_GRAPH(visit);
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
        [Route("graphvisitevaluation")]
        public IHttpActionResult TasVisitGraphEvaluation(TasVisitCE visit, int requestID)
        {
            try
            {
                if (visit != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_EVALUATION_GRAPH(visit);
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
        #endregion


        [HttpPost]
        [Route("visitFind")]
        public IHttpActionResult TasVisit_L(int VstID, int requestID)
        {
            try
            {
                if (VstID != 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        var dta = _atService.TasVisit_L(VstID);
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
    }
}
