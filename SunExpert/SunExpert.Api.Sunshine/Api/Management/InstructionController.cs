using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.Management.Domain;
using SunExpert.Management.ServiceInterface;

namespace SunExpert.Api.Sunshine.Api.Management
{
    [Authorize]
    public class InstructionController : BaseApiController
    {
        // GET: Instruction

        IManagementService _mangementService;
        private IHttpActionResult status;

        public InstructionController(IManagementService mangementService)
        {
            _mangementService = mangementService;
        }

        #region Instruction
        [HttpPost]
        [Route("api/instruction/")]
        public IHttpActionResult get([FromBody] MngInstructionCE ins, int requestID)
        {
            try
            {
                if (ins != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        ins = _mangementService.MngInstructionCERecord(ins);

                        return Ok(ins);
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
        [Route("api/instruction/save")]
        public IHttpActionResult Save([FromBody] MngInstruction ins, int requestID)
        {
            try
            {
                if (ins != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (ins.InsID == 0)
                            ins = _mangementService.MngInstructionInsert(ins, requestID);
                        else
                            ins = _mangementService.MngInstructionUpdate(ins, requestID);

                        return Ok(ins);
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
        [Route("api/instruction/pagination")]
        //  [Authorize]
        public IHttpActionResult MngInstructionCEPagination(DataTableRequest dt, int requestID)
        {
            try
            {
                if (dt != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        MngInstructionCE obj = dt.GetFilter<MngInstructionCE>();
                        DataTableAdapter dta;

                        //Por asistentes
                        if (obj.SecStatus == 1)
                            dta = _mangementService.MngInstructionCEByAttendancePagination(dt);
                        else // Por instructores
                            dta = _mangementService.MngInstructionCEByInstructorPagination(dt);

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

        #region Listado de Inducciones
        [HttpPost]
        [Route("api/instruction/paginationIns")]
        //  [Authorize]
        public IHttpActionResult InductionPagination(DataTableRequest dt, int requestID)
        {
            try
            {
                if (dt != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta;
                        dta = _mangementService.InstructionPagination(dt);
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
        [Route("api/instruction/saveMassive")]
        public IHttpActionResult SaveMassive(List<MngInstruction> ins, int requestID)
        {
            try
            {
                if (ins != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        _mangementService.MngInstructionInsertMassive(ins, requestID);
                        return Ok();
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
        [Route("api/instruction/search")]
        public IHttpActionResult MngInstruction_S(int requestID, string PrsDocumentNumber, DateTime? InsDate, DateTime? xxInsDate)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    MngInstruction data = _mangementService.MngInstruction_S(PrsDocumentNumber, InsDate, xxInsDate);
                    return Ok(data);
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

        #region Reportes
        [Route("api/instruction/reportbyWorker")]

        public HttpResponseMessage reportbyWorker(MngInstructionCE obj, int requestID)
        {

            if (obj != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    DataTable table = _mangementService.MngInstructionByWorkerReport(obj);

                    var resp = new HttpResponseMessage()
                    {
                        Content = new StreamContent(this.GetExcelGeneral(table, "REPORTE DE TRABAJADORES", " DESDE " + obj.InsDate.ToShortDateString() + " HASTA " + obj.InsDateEnd.ToShortDateString()).FileStream)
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
        [Route("api/instruction/excel")]

        public HttpResponseMessage MngInstructionByReport(DataTableRequest dt, int requestID)
        {

            if (dt != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    MngInstructionCE obj = dt.GetFilter<MngInstructionCE>();
                    DataTable table;

                    //Por asistentes
                    if (obj.SecStatus == 1)
                        table = _mangementService.MngInstructionByAttendanceReport(obj);
                    else // Por instructores
                        table = _mangementService.MngInstructionByInstructorReport(obj);

                    var resp = new HttpResponseMessage()
                    {
                        Content = new StreamContent(this.GetExcelGeneral(table, "REPORTE DE " + (obj.SecStatus == 1 ? "ASISTENCIAS A " : "") + "EVENTOS", obj.CtrStatus == 2 ? "PENDIENTES " : "" + " DESDE " + obj.InsDate.ToShortDateString() + " HASTA " + obj.InsDateEnd.ToShortDateString()).FileStream)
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
        #endregion

        #region Instruction Instructor
        [HttpPost]
        [Route("api/instructioninstructor/save")]
        public IHttpActionResult CreateInn([FromBody] MngInstructionInstructor iin, int requestID)
        {
            try
            {
                if (iin != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (iin.IinID == 0)
                            iin = _mangementService.MngInstructionInstructorInsert(iin, requestID);
                        else
                            iin = _mangementService.MngInstructionInstructorUpdate(iin, requestID);

                        return Ok(iin);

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
        [Route("api/instructioninstructor/pagination")]
        //  [Authorize]
        public IHttpActionResult MngInstructionInstructorPagination(DataTableRequest dt, int requestID)
        {
            try
            {
                if (dt != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _mangementService.MngInstructionInstructorCEByInstructionPagination(dt);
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

        #region Instruction Attendance
        [HttpPost]
        [Route("api/instructionattendance/save")]
        public IHttpActionResult CreateInn([FromBody] MngInstructionAttendance iin, int requestID)
        {
            try
            {
                if (iin != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (iin.IasID == 0)
                            iin = _mangementService.MngInstructionAttendanceInsert(iin, requestID);
                        else
                            iin = _mangementService.MngInstructionAttendanceUpdate(iin, requestID);

                        return Ok(iin);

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
        [Route("api/instructionattendance/paginationList")]
        public IHttpActionResult MngInstructionAttendancePagination_L(int IinID, string PrsDocumentNumber, DateTime IasDate, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_mangementService.MngInstructionAttendancePagination_L(IinID, PrsDocumentNumber, IasDate));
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
        [HttpPost]
        [Route("api/instructionattendance/paginationInducction")]
        public IHttpActionResult MngInstructionAttendancePagination_I(string PrsDocumentNumber, int type, int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_mangementService.MngInstructionAttendancePagination_I(PrsDocumentNumber, type));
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
        [HttpPost]
        [Route("api/instructionattendance/pagination")]
        //  [Authorize]
        public IHttpActionResult MngInstructionAttendancePagination(DataTableRequest dt, int requestID)
        {
            try
            {
                if (dt != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _mangementService.MngInstructionAttendanceCEByInstructionPagination(dt);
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
        [Route("api/instructionattendance/excel")]

        public HttpResponseMessage MngInstructionAttendanceReport(DataTableRequest dt, int requestID)
        {
            if (dt != null && requestID > 0)
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    MngInstructionCE obj = dt.GetFilter<MngInstructionCE>();
                    DataTable table;

                    table = _mangementService.MngInstructionAttendanceByInstructionReport(obj);

                    var resp = new HttpResponseMessage()
                    {
                        Content = new StreamContent(this.GetExcelGeneral(table, "REPORTE DE ASISTENCIA A EVENTO ", "").FileStream)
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
        #endregion

        [Route("api/instruction/getcentercost")]
        public IHttpActionResult GenCenterCost(int requestID)
        {

            try
            {
                if (requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        status = Ok(_mangementService.GenCenterCost());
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
    }
}