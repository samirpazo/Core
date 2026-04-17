using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Request;
using SunExpert.HumanResource.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnHoursWorked")]
    public class HmnHoursWorkedController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        private IHttpActionResult status;
        public HmnHoursWorkedController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }
        #region Paginate
        [Route("pagination")]
        public IHttpActionResult HmnHoursWorked_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _humanresourceService.HmnHoursWorked_P(dtr);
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
        #endregion
        #region updateCache
        [Route("updateCache")]
        public IHttpActionResult HmnHoursWorked_updateCache(int WkrID, DateTime StarTime, DateTime EndDate, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        bool dta = _humanresourceService.HmnHoursWorked_updateCache(WkrID, StarTime, EndDate, requestID);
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
        #endregion
        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnHoursWorked_L(HmnHoursWorkedFilter filter, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTable dta = _humanresourceService.HmnHoursWorked_L(filter);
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
        [Route("excel")]
        public HttpResponseMessage HmnHoursWorked_Excel(HmnHoursWorkedFilter obj, int requestID)
        {

            if (obj != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    DataTable table = _humanresourceService.HmnHoursWorked_L(obj);

                    var resp = new HttpResponseMessage()
                    {
                        Content = new StreamContent(this.GetExcelGeneral(table, "MUESTRA DE HORAS TRABAJADAS", " DESDE " + obj.InitDate.ToShortDateString() + " HASTA " + obj.EndDate.ToShortDateString()).FileStream)
                    };
                    resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    return resp;
                }
                else
                    return null;
            }
            else
                return null;
        }

        [HttpPost]
        [Route("listDaily")]
        public IHttpActionResult HmnHoursWorked_ListDaily(HmnHoursWorkedFilter filter, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTable dta = _humanresourceService.HmnHoursWorked_ListDaily(filter);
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
        [Route("excelDaily")]
        public HttpResponseMessage HmnHoursWorked_ExcelDaily(HmnHoursWorkedFilter obj, int requestID)
        {

            if (obj != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    DataTable table = _humanresourceService.HmnHoursWorked_ListDaily(obj);

                    var resp = new HttpResponseMessage()
                    {
                        Content = new StreamContent(this.GetExcelGeneral(table, "REPORTE DE HORAS SEMANAL", " DESDE " + obj.InitDate.ToShortDateString() + " HASTA " + obj.EndDate.ToShortDateString()).FileStream)
                    };
                    resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    return resp;
                }
                else
                    return null;
            }
            else
                return null;
        }

        [HttpPost]
        [Route("listMarkingWorker")]
        public IHttpActionResult HmnHoursWorked_ListMarkingWorker([FromBody] HmnHoursWorkedFilter filter, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTable dta = _humanresourceService.HmnHoursWorked_ListMarkingWorker(filter);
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
        [Route("excelMarkingWorker")]
        public HttpResponseMessage HmnHoursWorked_ExcelMarkingWorker(HmnHoursWorkedFilter obj, int requestID)
        {

            if (obj != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    DataTable table = _humanresourceService.HmnHoursWorked_ListMarkingWorker(obj);

                    var resp = new HttpResponseMessage()
                    {
                        Content = new StreamContent(this.GetExcelGeneral(table, "REPORTE DE CANTIDAD DE MARCACIONES", " DE " + obj.InitDate.ToShortDateString()).FileStream)
                    };
                    resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    return resp;
                }
                else
                    return null;
            }
            else
                return null;
        }

        [HttpPost]
        [Route("createReconsideration")]
        public IHttpActionResult HmnHoursWorked_CreateReconsideration(HmnScheduleCacheDetailConsideration sc, int requestID)
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    bool result = _humanresourceService.HmnHoursWorked_CreateReconsideration(sc, requestID);
                    return Ok(result);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            else
            {
                return BadRequest("Credenciales Incorrectas");
            }
        }

        [HttpPost]
        [Route("revertReconsideration")]
        public IHttpActionResult HmnHoursWorked_RevertReconsideration([FromBody] ReconsiderationHistory req, int requestID)
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    bool result = _humanresourceService.HmnHoursWorked_RevertReconsideration(req, requestID);
                    return Ok(result);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            else
            {
                return BadRequest("Credenciales Incorrectas");
            }
        }
        [HttpPost]
        [Route("reconsiderationHistory")]
        public IHttpActionResult HmnHoursWorked_ReconsiderationHistory([FromBody] ReconsiderationHistory req, int requestID)
        {
            if (req != null && requestID > 0 && req.CacheDetailID > 0)
            {
                int usrCurrent = GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<ReconsiderationHistory> result = _humanresourceService.HmnHoursWorked_ReconsiderationHistory(req.CacheDetailID);
                    return Ok(result);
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

        [HttpPost]
        [Route("DistributionCache")]
        public IHttpActionResult HmnAttendance_GenerateDistributionReport([FromBody] HmnHoursWorkedFilter obj, int requestID)
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    if (ModelState.IsValid)
                    {
                        DataTable result = _humanresourceService.HmnAttendance_GenerateDistributionReport(obj, requestID);
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest(ModelState);
                    }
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

        [HttpPost]
        [Route("exportToExcel")]
        public HttpResponseMessage HmnAttendance_GenerateDistributionExcel([FromBody] HmnHoursWorkedFilter obj, int requestID)
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    if (ModelState.IsValid)
                    {
                        //List<HmnScheduleCacheCE> table = _humanresourceService.HmnAttendance_GenerateDistributionExcel(obj, requestID);
                        DataTable table = _humanresourceService.HmnAttendance_GenerateDistributionExcel(obj, requestID);

                        var resp = new HttpResponseMessage()
                        {
                            Content = new StreamContent(this.GetExcelGeneral(table, "DISTRIBUCION ", " DESDE " + obj.InitDate.ToShortDateString() + " HASTA " + obj.EndDate.ToShortDateString()).FileStream)
                        };
                        resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                        return resp;
                        //return Ok(table);
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        [HttpPost]
        [Route("HoursWorkedExcel")]
        public HttpResponseMessage HoursWorked_ReportExcel([FromBody] HmnHoursWorkedFilter obj, int requestID)
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    if (ModelState.IsValid)
                    {
                        DataTable table = _humanresourceService.HoursWorked_ReportExcel(obj);

                        var resp = new HttpResponseMessage()
                        {
                            Content = new StreamContent(this.GetExcelGeneral(table, "MUESTRA DE HORAS TRABAJADAS", " DESDE " + obj.InitDate.ToShortDateString() + " HASTA " + obj.EndDate.ToShortDateString()).FileStream)
                        };
                        resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                        return resp;
                        //return Ok(table);
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        [HttpPost]
        [Route("validateConsolidated")]
        public IHttpActionResult HmnAttendance_ValidateConsolidated([FromBody] HmnHoursWorkedFilter obj, int requestID)
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    if (ModelState.IsValid)
                    {
                        DataTable result = _humanresourceService.HmnAttendance_ValidateConsolidated(obj, requestID);
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest(ModelState);
                    }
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
        [HttpPost]
        [Route("syncDay")]
        public IHttpActionResult HmnAttendance_SyncDay([FromBody] HmnHoursWorkedFilter obj, int requestID)
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    if (ModelState.IsValid)
                    {
                        bool result = _humanresourceService.HmnAttendance_SyncDay(obj, requestID);
                        return Ok();
                    }
                    else
                    {
                        return BadRequest(ModelState);
                    }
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

        #region consolidateReportP
        [HttpPost]
        [Route("consolidateReportP")]
        public IHttpActionResult HmnHoursWorked_ConsolidateReportP([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _humanresourceService.HmnHoursWorked_ConsolidateReportP(dtr);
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
        #endregion

        #region showDistribution
        [HttpPost]
        [Route("showDistribution")]
        public IHttpActionResult HmnHoursWorked_ShowDistribution([FromBody] HmnHoursWorkedFilter obj, int requestID)
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    if (ModelState.IsValid)
                    {
                        DataTable result = _humanresourceService.HmnHoursWorked_ShowDistribution(obj, requestID);
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest(ModelState);
                    }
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
        #endregion

        #region showHourBankPreview
        [HttpPost]
        [Route("showHourBankPreview")]
        public IHttpActionResult HmnHoursWorked_ShowHourBankPreview([FromBody] HmnHoursWorkedFilter obj, int requestID)
        {
            if (requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    if (ModelState.IsValid)
                    {
                        DataTable result = _humanresourceService.HmnHoursWorked_ShowHourBankPreview(obj, requestID);
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest(ModelState);
                    }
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
        #endregion
        #region updateStatusPayd
        [HttpPost]
        [Route("updateStatusPayd")]
        public IHttpActionResult HmnHoursWorked_updateStatusPayd(HmnScheduleCache cache, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        bool dta = _humanresourceService.HmnHoursWorked_updateStatusPayd(cache, requestID);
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
        #endregion

        #region changeStatusRest
        [HttpPost]
        [Route("changeStatusRest")]
        public IHttpActionResult HmnHoursWorked_ChangeStatusRest(HmnScheduleCache obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        bool dta = _humanresourceService.HmnHoursWorked_ChangeStatusRest(obj, requestID);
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
        #endregion

    }
}