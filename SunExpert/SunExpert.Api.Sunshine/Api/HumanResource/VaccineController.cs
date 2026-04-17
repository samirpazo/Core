using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    public class VaccineController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public VaccineController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }
        #region Obtencion de Usuario
        [HttpPost]
        [Route("api/vaccine/")]
        public IHttpActionResult get([FromBody] HmnVaccineCE vac, int requestID)
        {
            try
            {
                if (vac != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        vac = _humanresourceService.HmnVaccineCERecord(vac);

                        return Ok(vac);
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
        #endregion
        #region Paginado de Vacuna
        [HttpPost]
        [Route("api/vaccine/pagination")]
        public IHttpActionResult HmnVaccineByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    HmnVaccineCE obj = dtr.GetFilter<HmnVaccineCE>();

                    DataTableAdapter dta = _humanresourceService.HmnVaccineByPagination(dtr, obj);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");


            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
        #endregion
        #region Registro de Vacunas
        [HttpPost]
        [Route("api/vaccine/save")]
        public IHttpActionResult Save(HmnVaccine vac, int requestID)
        {
            try
            {
                if (vac != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (vac.VacID == 0)
                            vac = _humanresourceService.HmnVaccineInsert(vac, requestID);
                        else
                            vac = _humanresourceService.HmnVaccineUpdate(vac, requestID);

                        return Ok(vac);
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
        #endregion

        #region Registro Masivo
        [HttpPost]
        [Route("api/vaccine/saveMassive")]
        public IHttpActionResult HmnVaccineSaveMassive([FromBody] List<HmnVaccineMassive> dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    _humanresourceService.HmnVaccineSaveMassive(dtr);
                    return Ok();
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }
        #endregion

        #region Reporte Vacunas
        [HttpPost]
        [Route("api/vaccine/reportexcel")]
        //  [Authorize]
        public HttpResponseMessage ReportReceive(DataTableRequest dt, int requestID)
        {

            HmnVaccineCE obj = new HmnVaccineCE();
            DataTable table = null;
            string fileName = "";
            string filter = "";

            if (dt != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {

                    table = _humanresourceService.HmnVaccineReportReceive();
                    fileName = "Vacunas Covid";
                    filter = "Detalle de Vacunas Covid - Trabajadores";

                }
            }
            else
            {
                table = new DataTable();
            }
            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(table, fileName, filter).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;
        }
        #endregion
    }
}
