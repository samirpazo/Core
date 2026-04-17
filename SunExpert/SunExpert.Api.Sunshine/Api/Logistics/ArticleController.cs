using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/article")]
    public class ArticleController : BaseApiController
    {
        private ILogisticsService _logisticsService;

        public ArticleController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult LgsArticlePagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    List<LgsArticleCE> list = new List<LgsArticleCE> { };
                    LgsArticleCE obj = dtr.GetFilter<LgsArticleCE>();

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = new DataTableAdapter(0, list, 0);
                        if (obj.ArtCode != "" || obj.ArtName != "")
                        {
                            dta = _logisticsService.LgsArticles_P(dtr);
                            return Ok(dta);
                        }
                        else
                        {
                            return Ok(dta);
                        }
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
        [Route("entrada_articulos")]
        public IHttpActionResult LgsArticlesInput_List([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _logisticsService.LgsArticlesInput_List(dtr);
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
        [Route("salida_articulos")]
        public IHttpActionResult LgsArticlesOutput_List([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _logisticsService.LgsArticlesOutput_List(dtr);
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
        public IHttpActionResult Save([FromBody] LgsArticleCE art, int requestID)
        {
            try
            {
                if (art != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _logisticsService.LgsArticle_Save(art);

                        return Ok(art);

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
                    dt = _logisticsService.LgsArticleReport(dtr);
                    fileName = "Listado de Articulos";
                    filter = "Reporte generado:" + DateTime.Now.ToString();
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
                string mensagem = string.Format(ex.GetBaseException().Message);
                HttpError error = new HttpError(mensagem);
                return Request.CreateResponse(HttpStatusCode.NotFound, error);
                //return BadRequest(ex.GetBaseException().Message);
                //throw BadRequest(ex.GetBaseException().Message);
                //return ex.GetBaseException().Message;
            }
        }
    }
}
