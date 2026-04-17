using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Api.Sunshine.App_Start.Jobs;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/countingbocespresentation")]
    public class CountingBoxesPresentationController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;

        public CountingBoxesPresentationController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }

        /// <summary>
        /// Guarda UNA caja ENCOLÁNDOLA automáticamente (procesamiento en background)
        /// Cada petición se encola y se procesa secuencialmente
        /// </summary>
        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfCountingBoxesPresentation_S(PrfCountingBoxesPresentation CbpCode, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                {
                    return BadRequest("Credenciales Incorrectas");
                }

                // Encolar la caja para procesamiento en background
                string jobId = CountingBoxesPresentationJob.EnqueueSingleBox(CbpCode, requestID);

                return Ok(new
                {
                    success = true,
                    message = "Caja encolada para procesamiento",
                    jobId = jobId,
                    cbpCode = CbpCode.CbpCode
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("packingboxes")]
        public IHttpActionResult PrfCountingBoxesPresentation_BoxesPacking(PrfCountingBoxesPresentationCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<PrfCountingBoxesPresentationCE> list = new List<PrfCountingBoxesPresentationCE>();
                    list = _freshProductionService.PrfCountingBoxesPresentation_PackingBoxes(obj);
                    return Ok(list);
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

        #region Paginación
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfCountingBoxesPresentation_P(DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshProductionService.PrfCountingBoxesPresentation_P(dtr);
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
        [Route("paginationC")]
        public IHttpActionResult PrfCountingBoxesConsolidated_P(DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _freshProductionService.PrfCountingBoxesConsolidated_P(dtr);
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

        #region Guardado Masivo
        [HttpPost]
        [Route("tranferCountingBoxes")]
        public IHttpActionResult PrfCountingBoxesPresentation_T(List<PrfCountingBoxesPresentation> list, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    _freshProductionService.PrfCountingBoxesPresentation_T(list);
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
        #endregion
    }
}