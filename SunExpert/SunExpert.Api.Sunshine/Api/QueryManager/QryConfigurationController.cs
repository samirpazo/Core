using SunExpert.Helper.Plugin;
using SunExpert.QueryManager.Domain.Customize;
using SunExpert.QueryManager.Domain.Entity;
using SunExpert.QueryManager.ServiceInterface;
using System;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.QueryManager
{
    [Authorize]
    [RoutePrefix("api/qryconfiguration")]
    public class QryConfigurationController : BaseApiController
    {
        private IQueryManagerService _queryManagerService;

        public QryConfigurationController(IQueryManagerService _queryManagerService)
        {
            this._queryManagerService = _queryManagerService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult QryConfiguration_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _queryManagerService.QryConfiguration_P(dtr);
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
        public IHttpActionResult QryConfiguration_Save(QryConfiguration obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_queryManagerService.QryConfiguration_Save(obj));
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
        [Route("list")]
        public IHttpActionResult QryConfiguration_L([FromBody] QryConfigurationCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_queryManagerService.QryConfiguration_L(obj));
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
        [Route("querygeneral")]
        public IHttpActionResult QryGeneral(QryConfigurationCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_queryManagerService.QryGeneral(obj));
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
        [Route("downloadexcel")]
        public HttpResponseMessage QryDownload_Excel(QryConfigurationCE obj)
        {
            try
            {
                DataTable dt = this._queryManagerService.QryGeneral(obj);
                string fileName = obj.QryNameReport;
                string filter = "";

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter, obj.QryViewTitleExcel, obj.QryViewSubtitleExcel, obj.QryViewBorderExcel, obj.QryBgHeader, obj.QryColorHeader).FileStream)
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
        [Route("execuetSQL")]
        public IHttpActionResult execuetSQL(QryTransactSQL obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_queryManagerService.QryExecuteSQL(obj));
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
        [Route("paginationToken")]
        public IHttpActionResult QryPaginationToken_L(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_queryManagerService.QryPaginationToken_L(requestID));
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
        [Route("createdToken")]
        public IHttpActionResult QryCreatedToken_I(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_queryManagerService.QryCreatedToken_I(requestID));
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
        [Route("executeSP")]
        [AllowAnonymous]
        public IHttpActionResult ExecuteStoredProcedureSafely(QryTransactSQL obj)
        {
            try
            {
                if (obj.Token == null)
                {
                    return BadRequest("Credenciales Incorrectas");
                }

                var token = _queryManagerService.QryPaginationToken_V(obj.Token);
                if (token.PtkToken != null)
                {
                    return Ok(_queryManagerService.ExecuteStoredProcedureSafely(obj));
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
        [Route("downloadexcelTransactSQL")]
        public HttpResponseMessage QryDownload_ExcelTransactSQL(QryTransactSQL obj)
        {
            try
            {
                DataTable dt = this._queryManagerService.QryExecuteSQL(obj);
                string fileName = obj.TransactSQL;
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



    }
}