using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/ProgrammingStorageMaquila")]
    public class TasProgrammingStorageMaquilaController : BaseApiController
    {
        #region Variables

        private IHttpActionResult status;
        private ITechnicalAssistanceService _technicalAssistanceService;

        #endregion

        #region Constructor
        public TasProgrammingStorageMaquilaController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        #endregion

        #region Programming Storage

        #region Programming Storage - Paginated
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasProgrammingStorageMaquila_P([FromBody] DataTableRequest dtr,
                                                                         int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasProgrammingStorageMaquila_P(dtr);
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
        public IHttpActionResult TasProgrammingStorageMaquila_S([FromBody] TasProgrammingStorageMaquilaFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
 
                        int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                        if (usrCurrent == requestID)
                        {
                             List<TasProgrammingStorageMaquilaDetailCE> lst = _technicalAssistanceService.TasProgrammingStorageMaquila_S(obj);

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
        public IHttpActionResult TasProgrammingStorageMaquila_Duplicate(TasProgrammingStorageMaquila obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasProgrammingStorageMaquila_Duplicate(obj));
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
        public IHttpActionResult TasProgrammingStorageMaquila_Save(TasProgrammingStorageMaquila obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasProgrammingStorageMaquila_Save(obj));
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
        public IHttpActionResult TasProgrammingStorageMaquila_D(TasProgrammingStorageMaquila obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasProgrammingStorageMaquila_D(obj));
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
        public IHttpActionResult TasReceptionStorageMaquila_Save(TasReceptionStorage obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasReceptionStorageMaquila_Save(obj));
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
        public IHttpActionResult TasReceptionStorageMaquila_P([FromBody] DataTableRequest dtr,
                                                                         int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasReceptionStorageMaquila_P(dtr);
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
        public IHttpActionResult TasReceptionStorageMaquila_S([FromBody] TasProgrammingStorageMaquilaFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {

                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        List<TasReceptionStorageDetailCE> lst = _technicalAssistanceService.TasReceptionStorageMaquila_S(obj);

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
        public IHttpActionResult TasRceptionStorageMaquilaDetail_Anulate(TasProgrammingStorageMaquilaDetail obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasRceptionStorageMaquilaDetail_Anulate(obj));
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

        #region Guardar FreshReception Directo

        [HttpPost]
        [Route("saveDirect")]
        public IHttpActionResult TasProgrammingStorageMaquila_SaveDirect(TasProgrammingStorageMaquila_SaveDirect obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    status = Ok(_technicalAssistanceService.TasProgrammingStorageMaquila_SaveDirect(obj));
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