using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using Newtonsoft.Json;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.ServiceInterface;


namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    public class HouseholdAllowanceController : BaseApiController
    {

        // GET: HouseholdAllowance
        IHumanResourceService _humanresourceService;
        public HouseholdAllowanceController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }
        #region householdallowance
        [HttpPost]
        [Route("api/householdallowance/")]
        public IHttpActionResult get([FromBody] HmnHouseHoldAllowanceCE hac, int requestID)
        {
            try
            {
                if (hac != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        hac = _humanresourceService.HmnHouseHoldAllowanceCERecord(hac);

                        return Ok(hac);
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
        [Route("api/householdallowance/parameter")]
        public IHttpActionResult getparameter(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    HmnHouseHoldAllowanceCE obj = new HmnHouseHoldAllowanceCE();
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        obj.EdadAsignacionFamiliar = ParameterDev.EdadAsignacionFamiliar;
                        obj.EdadAsignacionFamiliarExcepcion = ParameterDev.EdadAsignacionFamiliarExcepcion;

                        return Ok(obj);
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
        [Route("api/householdallowance/pagination")]
        //  [Authorize]
        public IHttpActionResult HmnHouseholdAllowanceByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _humanresourceService.HmnHouseholdAllowanceByPagination(dtr, 1);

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
                return BadRequest(e.GetBaseException().Message);
            }

        }

        [HttpPost]
        [Route("api/householdallowance/save")]
        public IHttpActionResult Save([FromBody] HmnHouseholdAllowance hac, int requestID)
        {
            try
            {
                if (hac != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (hac.HacID > 0)
                            hac = _humanresourceService.HmnHouseholdAllowanceUpdate(hac, requestID);
                        else
                            hac = _humanresourceService.HmnHouseholdAllowanceInsert(hac, requestID);

                        return Ok(hac);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");

                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
        [HttpPost]
        [Route("api/householdallowance/savedocument")]
        public IHttpActionResult SaveDocument([FromBody] HmnHouseholdAllowanceDocument hdc, int requestID)
        {
            try
            {
                if (hdc != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        hdc = _humanresourceService.HmnHouseholdAllowanceDocumentSave(hdc, requestID);

                        return Ok(hdc);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");

                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
        [HttpPost]
        [Route("api/householdallowance/documentpagination")]
        //  [Authorize]
        public IHttpActionResult HmnHouseholdAllowanceDocumentByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _humanresourceService.HmnHouseholdAllowanceDocumentByPagination(dtr);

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
                return BadRequest(e.GetBaseException().Message);
            }

        }
        #endregion

        #region householdallowancedetail
        [HttpPost]
        [Route("api/householdallowancedetail/pagination")]
        //[Authorize]
        public IHttpActionResult HouseHoldAllowanceDetailByPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                var h = JsonConvert.SerializeObject(dtr.filter);

                HmnHouseHoldAllowanceDetailCE had = JsonConvert.DeserializeObject<HmnHouseHoldAllowanceDetailCE>(h);

                if (dtr != null && had.HacID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _humanresourceService.HmnHouseholdAllowanceDetailByPagination(dtr, had);
                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                return Ok(new DataTableAdapter(0, new List<HmnHouseHoldAllowanceDetailCE>(), 0));
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }

        [HttpPost]
        [Route("api/householdallowancedetail/save")]
        public IHttpActionResult SaveDetail([FromBody] HmnHouseholdAllowanceDetail had, int requestID)
        {
            try
            {
                if (had != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (had.HadID > 0)
                            had = _humanresourceService.HmnHouseholdAllowanceDetailUpdate(had, requestID);
                        else
                            had = _humanresourceService.HmnHouseholdAllowanceDetailInsert(had, requestID);

                        return Ok(had);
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

        [HttpPost]
        [Route("api/householdallowance/report")]
        //  [Authorize]
        public HttpResponseMessage ReportReceive(int tp, int id, string init, string end)
        {

            HmnHouseholdAllowance obj = new HmnHouseholdAllowance();
            DataTable dt = null;
            string fileName = "";
            string filter = "";

            switch (tp)
            {
                case 1:
                    if (id > 0 && init != null && end != null)
                    {
                        obj.HacPayDate = DateTime.Parse(init);
                        obj.HacRegisterDate = DateTime.Parse(end);
                        obj.HacID = (int)id;
                        dt = _humanresourceService.HmnHouseholdAllowanceReportReceive(obj);
                        fileName = "Trabajadores que reciben Asignación Familiar";
                        filter = "Fecha Pago: " + init + " - " + end;
                    }
                    break;
                case 2:
                    if (end != null)
                    {
                        obj.HacRegisterDate = DateTime.Parse(end);
                        dt = _humanresourceService.HmnHouseholdAllowanceReport18Years(obj);
                        fileName = "Hijos proximos a cumplir 18 Años";
                        filter = "Hasta: " + end;
                    }
                    break;
                case 3:
                    dt = _humanresourceService.HmnHouseholdAllowanceReportChild(obj);
                    fileName = "Hijos de los trabajadores";
                    filter = "Hasta: " + DateTime.Now.ToString("dd/mm/yyyy");
                    break;
            }
            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;


        }




    }

}