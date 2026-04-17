using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/ProgrammingStorage")]
    public class ProgrammingStorageController : BaseApiController
    {
        #region Variables

        private IHttpActionResult status;
        private ITechnicalAssistanceService _technicalAssistanceService;

        #endregion

        #region Constructor
        public ProgrammingStorageController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        #endregion

        #region Programming Storage

        #region Programming Storage - Paginated
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasProgrammingStorage_P([FromBody] DataTableRequest dtr,
                                                                         int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasProgrammingStorage_P(dtr);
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

        #region Programming Storage - Obtener Registro

        [HttpPost]
        [Route("GetRecord")]
        public IHttpActionResult TasProgrammingStorage_S([FromBody] TasProgrammingStorageFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {

                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<TasProgrammingStorageDetailCE> lst = _technicalAssistanceService.TasProgrammingStorage_S(obj);

                        status = Ok(lst);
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

        #region Programming Storage - Duplicar registro

        [HttpPost]
        [Route("duplicate")]
        public IHttpActionResult TasProgrammingStorage_Duplicate(TasProgrammingStorage obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasProgrammingStorage_Duplicate(obj));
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

        #region Programming Storage - Save
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasProgrammingStorage_Save(TasProgrammingStorage obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasProgrammingStorage_Save(obj));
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

        #region Programming Storage - Delete
        [HttpPost]
        [Route("delete")]
        public IHttpActionResult TasProgrammingStorage_D(TasProgrammingStorage obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasProgrammingStorage_D(obj));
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

        #region Reception Storage - Recepcionar
        [HttpPost]
        [Route("saveItem")]
        public IHttpActionResult TasReceptionStorage_Save(TasReceptionStorage obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasReceptionStorage_Save(obj));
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

        #region Reception Storage - Paginated Reception
        [HttpPost]
        [Route("paginationReception")]
        public IHttpActionResult TasReceptionStorage_P([FromBody] DataTableRequest dtr,
                                                                         int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasReceptionStorage_P(dtr);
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

        #region Reception Storage - Obtener detalles

        [HttpPost]
        [Route("GetReceptionDetail")]
        public IHttpActionResult TasReceptionStorage_S([FromBody] TasProgrammingStorageFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {

                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<TasReceptionStorageDetailCE> lst = _technicalAssistanceService.TasReceptionStorage_S(obj);

                        status = Ok(lst);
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

        #region Reception Storage - Anular Item detalle
        [HttpPost]
        [Route("removeItem")]
        public IHttpActionResult TasRceptionStorageDetail_Anulate(TasProgrammingStorageDetail obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasRceptionStorageDetail_Anulate(obj));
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





        #endregion
    }
}