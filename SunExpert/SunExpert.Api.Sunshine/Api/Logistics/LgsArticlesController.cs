using System;
using System.Web;
using System.Web.Http;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Logistics.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Logistics
{
    [Authorize]
    [RoutePrefix("api/articles")]
    public class LgsArticlesController : BaseApiController
    {
        private ILogisticsService _logisticsService;
        public LgsArticlesController(ILogisticsService _logisticsService)
        {
            this._logisticsService = _logisticsService;
        }


        #region actualizar dias desbloqueo
        [HttpPost]
        [Route("updatedayunlock")]
        public IHttpActionResult LgsArticleSap_UpdateDayUnlock(LgsArticleCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_logisticsService.LgsArticleSap_UpdateDayUnlock(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region listado de artículos SAP
        [HttpPost]
        [Route("listarticlesap")]
        public IHttpActionResult LgsArticleSap_List(LgsArticleSapFilter fil, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_logisticsService.LgsArticleSap_List(fil));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        //[HttpPost]
        //[Route("pagination")]
        //public IHttpActionResult LgsArticlesPagination([FromBody] DataTableRequest dtr, int requestID)
        //{
        //    if (dtr != null && requestID > 0)
        //    {
        //        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

        //        if (usrCurrent == requestID)
        //        {

        //            DataTableAdapter dta = _logisticsService.LgsArticless_P(dtr);
        //            return Ok(dta);
        //        }
        //        else
        //            return BadRequest("Credenciales Incorrectas");
        //    }
        //    else
        //        return BadRequest("Credenciales Incorrectas");
        //}

        //[HttpPost]
        //[Route("save")]
        //public IHttpActionResult Save([FromBody] LgsArticles art, int requestID)
        //{
        //    try
        //    {
        //        if (art != null && requestID > 0)
        //        {
        //            int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

        //            if (usrCurrent == requestID)
        //            {
        //                _logisticsService.LgsArticles_Save(art);

        //                return Ok(art);

        //            }
        //            else
        //                return BadRequest("Credenciales Incorrectas");
        //        }
        //        else
        //            return BadRequest("Credenciales Incorrectas");
        //    }
        //    catch (Exception e)
        //    {
        //        return BadRequest(e.GetBaseException().Message);
        //    }

        //}
        //[HttpPost]
        //[Route("articleslist")]
        //public IHttpActionResult Lgsarticles_List(string Search, int requestID)
        //{
        //    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
        //    if (usrCurrent == requestID)
        //    {
        //        List<LgsArticlesCE> dta = _logisticsService.LgsArticles_List(Search);
        //        return Ok(dta);
        //    }
        //    else
        //        return BadRequest("Credenciales Incorrectas");
        //}


    }
}