using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Web;
using System.Web.Http;
using CrystalDecisions.CrystalReports.Engine;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Service;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.Logger;


namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    public class AdmonitionController : BaseApiController
    {
        // GET: Admonition
        IHumanResourceService _humanresourceService;
        public AdmonitionController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }
        [HttpPost]
        [Route("api/admonition/")]
        public IHttpActionResult get([FromBody] HmnAdmonitionCE adm, int requestID)
        {
            try
            {
                if (adm != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        adm = _humanresourceService.HmnAdmonitionCERecord(adm);

                        return Ok(adm);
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
        [Route("api/admonition/pagination")]
        //  [Authorize]
        public IHttpActionResult HmnAdminitionByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    HmnAdmonitionCE obj = dtr.GetFilter<HmnAdmonitionCE>();

                    DataTableAdapter dta = _humanresourceService.HmnAdmonitionByPagination(dtr, obj);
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

        [HttpPost]
        [Route("api/admonition/adminitionByNtpID")]
        //  [Authorize]
        public IHttpActionResult HmnAdminitionByNtpID(int NtpID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    HmnAdmonitionCE dta = _humanresourceService.HmnAdminitionByNtpID(NtpID);
                    return Ok(dta);
                }
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("api/admonition/save")]
        public IHttpActionResult Save([FromBody] HmnAdmonition adm, int requestID)
        {
            try
            {
                if (adm != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        adm.TypeDocument = (byte)3;

                        if (adm.AdmID == 0)
                            adm = _humanresourceService.HmnAdmonitionInsert(adm, requestID);
                        else
                            adm = _humanresourceService.HmnAdmonitionUpdate(adm, requestID);

                        return Ok(adm);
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
        [Route("api/admonition/reportexcel")]
        //  [Authorize]
        public HttpResponseMessage ReportReceive(int typepayroll, byte type)
        {

            HmnAdmonitionCE obj = new HmnAdmonitionCE();
            DataTable dt = null;
            string fileName = "";
            string filter = "";

            if (typepayroll > 0 && type > 0)
            {
                obj.TypePayroll = (int)typepayroll;
                obj.TypeAdmonition = (byte)type;
                dt = _humanresourceService.HmnAdmonitionReportReceive(obj);
                fileName = "Amonestaciones";
                filter = "Detalle de Amonestaciones de Trabajadores";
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
        #region AdmonitionDocument
        [HttpPost]
        [Route("api/admonitiondocument/save")]
        public IHttpActionResult Save([FromBody] HmnAdmonitionDocument adc, int requestID)
        {
            try
            {
                if (adc != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        if (adc.AdcID == 0)
                            adc = _humanresourceService.HmnAdmonitionDocumentInsert(adc, requestID);
                        else
                            adc = _humanresourceService.HmnAdmonitionDocumentUpdate(adc, requestID);

                        return Ok(adc);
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
        [Route("api/admonitiondocument/pagination")]
        //  [Authorize]
        public IHttpActionResult HmnAdminitionDocumentByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    DataTableAdapter dta = _humanresourceService.HmnAdmonitionDocumentCEByAdmonitionPagination(dtr);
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

        [HttpPost]
        [Route("api/admonition/report")]
        public HttpResponseMessage PrintReportAdmonition(HmnAdmonitionCE adm)
        {
            try
            {
                Stream st = null;
                if (adm != null)
                {
                    ReportDocument report = new ReportDocument();
                    report = DocumentAdmonition(adm);
                    st = CrystalHelper.ReportDocumentToStream(report);
                }

                if (st == null)
                {
                    st = new MemoryStream();
                }

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(new System.Web.Mvc.FileStreamResult(st, MediaTypeNames.Application.Pdf).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Pdf);
                return resp;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                //throw ex.GetBaseException();
                return Request.CreateResponse(HttpStatusCode.BadRequest, "ocurrio un problema.");
            }

        }
        private ReportDocument DocumentAdmonition(HmnAdmonitionCE adm)
        {
            string nombreDocumento = "";
            //Traer Amonestacion
            HmnAdmonitionCE obj = new HmnAdmonitionCE();
            obj.AdmID = (int)adm.AdmID;
            obj = _humanresourceService.HmnAdmonitionCE_Admonition(adm);


            List<HmnAdmonitionCE> amonestaciones = new List<HmnAdmonitionCE>();
            amonestaciones.Add(obj);

            nombreDocumento = "AP-" + DateTime.Now.Year + "-" + obj.AdmDocumentNumber;

            ReportDocument report = new ReportDocument();
            report.Load(CrystalDirectoryDev + "rptAdmonition.rpt");
            DataSet ds = new DataSet();

            //
            DataTable dtAdmonition = CrystalHelper.ConvertToDev<HmnAdmonitionCE>(amonestaciones);
            dtAdmonition.TableName = "Admonition";
            ds.Tables.Add(dtAdmonition);

            report.SetDataSource(ds);
            return report;
        }
        #endregion

        [HttpPost]
        [Route("api/admonition/changeStatus")]
        public IHttpActionResult HmnAdmonition_changeStatus(HmnAdmonitionCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        return Ok(_humanresourceService.HmnAdmonition_changeStatus(obj));
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }


    }
}