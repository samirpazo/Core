using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.InformationTechnology
{
    [Authorize]
    [RoutePrefix("api/TicEquipment")]
    public class TicEquipmentController : BaseApiController
    {
        private IInformationTechnologyService _informationTechnologyService;
        private IHttpActionResult status;

        public TicEquipmentController(IInformationTechnologyService _informationTechnologyService)
        {
            this._informationTechnologyService = _informationTechnologyService;
        }

        #region Paginacion
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TicEquipment_P(DataTableRequest obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipment_P(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciañes Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }
                return status;
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Guardar
        [HttpPost]
        [Route("save")]
        public IHttpActionResult TicEquipment_Save(TicEquipment obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipment_Save(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion


        #region Listar y buscar
        [HttpPost]
        [Route("list")]
        public IHttpActionResult TicEquipment_L(TicEquipmentListFilter obj, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipment_L(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion

        #region Historial Asignaciones Equipo
        [HttpPost]
        [Route("history")]
        public IHttpActionResult TicEquipment_H(int CgeID, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipment_H(CgeID));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion


        #region Dashboard Estadisticas
        [HttpPost]
        [Route("statistics")]
        public IHttpActionResult statistics(int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.statistics());
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion

        #region Listar solo por serie
        [HttpPost]
        [Route("findBySerie")]
        public IHttpActionResult TicEquipment_BySerie(TicEquipmentListFilter obj, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipment_BySerie(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion


        #region Exportar Excel 
        [HttpPost]
        [Route("excel")]
        public HttpResponseMessage TicEquipment_Excel([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (dtr != null && requestID > 0)
                {
                    TicEquipmentFilter flt = dtr.GetFilter<TicEquipmentFilter>();
                    dtr.length = -1;
                    DataTableConverter converter = new DataTableConverter();
                    var listPag = ((List<TicEquipmentCE>)_informationTechnologyService.TicEquipment_P(dtr).data);

                    var list = listPag.Select(v => new TicEquipmentExcelCE()
                    {
                        CgeID = v.CgeID,
                        CgeTypeEquipmentName = v.CgeTypeEquipmentName,
                        CgeTypeAssignsName = v.CgeTypeAssignsName,
                        CgeTypeTenureText = v.CgeTypeTenureText,
                        CgeBrandName = v.CgeBrandName,
                        CgeModelName = v.CgeModelName,
                        CgeStatusName = v.CgeStatusName,
                        NtpFullName = v.NtpFullName,
                        AreName = v.AreName,
                        CgeSerie = v.CgeSerie,
                        CgeHostname = v.CgeHostname,
                        CgeAnydesk = v.CgeAnydesk,

                    }).ToList();
                    dt = converter.ToDataTable(list);
                    fileName = "Listado de Equipos TI";
                    //filter = "Listado de Equipos TI en fecha:" + obj.CgeDateFrom.ToString() + " - " + obj.CgeDateUntil.ToString();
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
        #endregion


        #region Detalle Alquiler
        [HttpPost]
        [Route("TicEquipmentRental")]
        public IHttpActionResult TicEquipmentRental_Detail(TicEquipmentAccessoryFilter obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicEquipmentRental_Detail(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion


        #region Detalle Alquiler
        [HttpPost]
        [Route("TicSaveRental")]
        public IHttpActionResult TicSaveRental(TicEquipmentRental obj, int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_informationTechnologyService.TicSaveRental(obj));
                    }
                    else
                    {
                        status = BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    status = BadRequest("Credenciales Incorrectas");
                }

                return status;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.GetBaseException().Message);
            }
        }
        #endregion
    }
}
