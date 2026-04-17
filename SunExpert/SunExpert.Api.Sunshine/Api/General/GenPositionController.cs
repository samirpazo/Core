using CrystalDecisions.CrystalReports.Engine;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.General.Service;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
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


namespace SunExpert.Api.Sunshine.Api.General
{
    [RoutePrefix("api/position")]
    [System.Web.Http.Authorize]
    public class GenPositionController : BaseApiController
    {
        // GET: GenPosition
        IGeneralService _generalService;
        public GenPositionController()
        {
            _generalService = new GeneralService();
        }

        #region Agregar observaciones a un cargo
        [HttpPost]
        [Route("genpositionobservationsave")]
        public IHttpActionResult GenPositionObservation_Save(GenPositionObservation obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    _generalService.GenPositionObservation_Save(obj);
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


        #region Listar observaciones a un cargo
        [HttpPost]
        [Route("genpositionobservationlist")]
        public IHttpActionResult GenPositionObservation_L(GenPositionObservationFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_generalService.GenPositionObservation_L(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("genpositionobservationlistrecord")]
        public IHttpActionResult GenPositionObservation_L_R(GenPositionFunctionRecordCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_generalService.GenPositionObservation_L_R(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("genpositionreportlistrecord")]
        public IHttpActionResult GenPositionreport_L_R(GenPositionReportRecordCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_generalService.GenPositionreport_L_R(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("genpositionindicatorlistrecord")]
        public IHttpActionResult GenPositionIndicator_L_R(GenPositionIndicatorRecordCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_generalService.GenPositionIndicator_L_R(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("genpositionprofilelistrecord")]
        public IHttpActionResult GenPositionProfile_L_R(GenPositionProfileRecordCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_generalService.GenPositionProfile_L_R(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        #endregion

        #region ReportPosition
        [HttpPost]
        [Route("reportpdf")]
        public HttpResponseMessage PrintReportPosition(int? PstID)
        {
            Stream st = null;
            try
            {

                if (PstID != null)
                {
                    var httpRequest = HttpContext.Current.Request;
                    HttpPostedFile s = null;
                    if (httpRequest.Files.Count > 0) s = httpRequest.Files[0];
                    ReportDocument report = new ReportDocument();
                    report = Organigrama((int)PstID, s);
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
        private ReportDocument Organigrama(int id, HttpPostedFile image)
        {
            using (var binaryReader = new BinaryReader(image.InputStream))
            {
                byte[] imageArray = binaryReader.ReadBytes(image.ContentLength);
                List<GenPositionCE> list = new List<GenPositionCE>();
                GenPositionCE p = _generalService.GenPositionReport(new GenPositionCE { PstID = id });
                list.Add(p);

                ReportDocument report = new ReportDocument();
                report.Load(CrystalDirectoryDev + "rptPositionOrg.rpt");

                DataSet ds = new DataSet();
                if (list.Count == 1) list[0].PstImagen = imageArray;
                DataTable dtMev = CrystalHelper.ConvertToDev(list);
                dtMev.TableName = "PositionCE";
                ds.Tables.Add(dtMev);
                //
                DataTable dtReport = CrystalHelper.ConvertToDev(p.ReportsList);
                dtReport.TableName = "ReportPosition";
                ds.Tables.Add(dtReport);
                //
                DataTable dtFunction = CrystalHelper.ConvertToDev(p.FunctionsList);
                dtFunction.TableName = "FunctionPosition";
                ds.Tables.Add(dtFunction);
                //
                DataTable dtAcademic = CrystalHelper.ConvertToDev(p.AcademicTrainingList);
                dtAcademic.TableName = "AcademicTraining";
                ds.Tables.Add(dtAcademic);

                DataTable dtCompetitions = CrystalHelper.ConvertToDev(p.CompetitionsList);
                dtCompetitions.TableName = "Competitions";
                ds.Tables.Add(dtCompetitions);

                DataTable dtComplementary = CrystalHelper.ConvertToDev(p.ComplementaryList);
                dtComplementary.TableName = "ComplementaryKnowledge";
                ds.Tables.Add(dtComplementary);

                DataTable dtExperience = CrystalHelper.ConvertToDev(p.ExperienceList);
                dtExperience.TableName = "Experience";
                ds.Tables.Add(dtExperience);

                DataTable dtIndicator = CrystalHelper.ConvertToDev(p.IndicatorsList);
                dtIndicator.TableName = "Indicator";
                ds.Tables.Add(dtIndicator);

                report.SetDataSource(ds);
                return report;
            }
        }
        #endregion

        #region position
        [HttpPost]
        [Route("labor_regime_list")]
        public IHttpActionResult LaborRegimeList()
        {
            try
            {

                return Ok(_generalService.GenLaborRegimeList());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("paginate")]

        public IHttpActionResult GenPositionByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    DataTableAdapter dta = _generalService.GenPositionByPagination(dtr);
                    return Ok(dta);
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
        [Route("create")]
        public IHttpActionResult Create([FromBody] GenPosition pst, int usrID)
        {
            try
            {
                if (pst != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == usrID)
                    //{
                    int response = _generalService.GenPositionInsert(pst, usrID);

                    return Ok(new { usrID = response });

                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("update")]
        public IHttpActionResult Update([FromBody] GenPosition pst, int requestID)
        {
            try
            {
                if (pst != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == requestID)
                    //{
                    int response = _generalService.GenPositionUpdate(pst, requestID);

                    return Ok(new { usrID = response });
                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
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
        [Route("positionByID")]
        //  [Authorize]
        public IHttpActionResult GenPositionByID(int pst, int requestID)
        {
            try
            {
                if (pst > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        GenPositionCriticCE dta = _generalService.GenPositionByID(pst);
                        return Ok(dta);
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
        [Route("positionrecord")]
        //  [Authorize]
        public IHttpActionResult GenPositionRecord(int pst)
        {
            try
            {
                if (pst > 0)
                {
                    GenPositionCE dta = _generalService.GenPositionRecord(pst);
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
        [Route("positionexport")]
        //  [Authorize]
        public HttpResponseMessage GenPositionExport()
        {

            DataTable dta = _generalService.GenPositionsExport();


            var resp = new HttpResponseMessage()
            {
                Content = new StreamContent(this.GetExcelGeneral(dta, "REPORTE DE CARGOS ", "Fecha: " + DateTime.Now.ToString("dd/MM/yyyy")).FileStream)
            };

            resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            return resp;

        }

        [HttpPost]
        [Route("positionorganization")]
        //  [Authorize]
        public IHttpActionResult GenPositionsOrganization(byte TypePosition)
        {
            try
            {
                if (TypePosition > 0)
                {
                    List<GenPositionCE> dta = _generalService.GenPositionsOrganization(TypePosition);
                    return Ok(dta);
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
        #region GenPositionFunctions
        [HttpPost]
        [Route("positionfuctions")]
        //  [Authorize]
        public IHttpActionResult GenPositionFunctionByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    DataTableAdapter dta = _generalService.GenPositionFunctionByPagination(dtr);
                    return Ok(dta);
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
        [Route("fuctionsprimary")]
        //  [Authorize]
        public IHttpActionResult GenPositionFunctionsPrincipal(int pstid)
        {

            try
            {
                List<GenPositionFunctionCE> list = new List<GenPositionFunctionCE>();

                GenPosition obj = new GenPosition();
                if (pstid > 0)
                {
                    obj.PstID = (int)pstid;
                    list = _generalService.GenPositionFunctionsPrincipal(obj);
                    return Ok(list);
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
        [Route("createfuction")]
        public IHttpActionResult CreateFuction([FromBody] GenPositionFunction pfn, int usrID)
        {
            try
            {
                if (pfn != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == usrID)
                    //{
                    int response = _generalService.GenPositionFunctionInsert(pfn, usrID);

                    return Ok(new { usrID = response });

                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("updatefuction")]
        public IHttpActionResult UpdateFuction([FromBody] GenPositionFunction pfn, int requestID)
        {
            try
            {
                if (pfn != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == requestID)
                    //{
                    int response = _generalService.GenPositionFunctionUpdate(pfn, requestID);

                    return Ok(new { usrID = response });
                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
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
        #region GenPositionProfiles
        [HttpPost]
        [Route("profiles")]
        [Authorize]
        public IHttpActionResult GenPositionProfileByPagination([FromBody] DataTableRequest dtr)
        {

            try
            {
                GenPosition obj = dtr.GetFilter<GenPosition>();

                if (dtr != null)
                {
                    DataTableAdapter dta = _generalService.GenPositionProfileByPagination(dtr, obj);
                    return Ok(dta);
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
        [Route("profileexperience")]
        //  [Authorize]
        public IHttpActionResult ProfilesAcademic(int pstid)
        {
            try
            {
                GenPosition obj = new GenPosition();
                if (pstid > 0)
                {
                    obj.PstID = (int)pstid;
                    List<GenPositionProfileCE> list = _generalService.GenPositionProfilesDetail(obj, 1087);  //Def Programación Academica
                    DataTableAdapter dt = new DataTableAdapter(0, list, 1);
                    return Ok(dt);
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
        [Route("profileacademic")]
        //  [Authorize]
        public IHttpActionResult ProfilesAcademic(int pstid, int grpid)
        {
            try
            {
                GenPosition obj = new GenPosition();
                if (pstid > 0 && grpid > 0)
                {
                    obj.PstID = (int)pstid;
                    List<GenPositionProfileCE> list = _generalService.GenPositionProfilesDetail(obj, 1084);  //Def Programación Academica
                    DataTableAdapter dt = new DataTableAdapter(0, list, 1);
                    return Ok(dt);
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
        [Route("profilecompetition")]
        //  [Authorize]
        public IHttpActionResult ProfilesCompetition(int pstid, int grpid)
        {
            try
            {
                GenPosition obj = new GenPosition();
                if (pstid > 0 && grpid > 0)
                {
                    obj.PstID = (int)pstid;
                    List<GenPositionProfileCE> list = _generalService.GenPositionProfilesDetail(obj, 1086);  //Def Programación Academica
                    DataTableAdapter dt = new DataTableAdapter(0, list, 1);
                    return Ok(dt);
                }
                else
                    return BadRequest("Credenciales Incorrectas");


            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }
        //ProfilesComplementary
        [HttpPost]
        [Route("profilecomplementary")]
        //  [Authorize]
        public IHttpActionResult ProfilesComplementary(int pstid, int grpid)
        {
            try
            {
                GenPosition obj = new GenPosition();
                if (pstid > 0 && grpid > 0)
                {
                    obj.PstID = (int)pstid;
                    List<GenPositionProfileCE> list = _generalService.GenPositionProfilesDetail(obj, 1085);  //Def Programación Academica
                    DataTableAdapter dt = new DataTableAdapter(0, list, 1);
                    return Ok(dt);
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
        [Route("createprofile")]
        public IHttpActionResult CreateProfile([FromBody] GenPositionProfile ppr, int usrID)
        {
            try
            {
                if (ppr != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == usrID)
                    //{
                    int response = _generalService.GenPositionProfileInsert(ppr, usrID);

                    return Ok(new { usrID = response });

                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("updateprofile")]
        public IHttpActionResult UpdateProfile([FromBody] GenPositionProfile ppr, int requestID)
        {
            try
            {
                if (ppr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == requestID)
                    //{
                    int response = _generalService.GenPositionProfileUpdate(ppr, requestID);

                    return Ok(new { usrID = response });
                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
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
        #region GenPositionReport
        [HttpPost]
        [Route("positionreport")]
        //  [Authorize]
        public IHttpActionResult GenPositionReportByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    GenPosition obj = dtr.GetFilter<GenPosition>();

                    DataTableAdapter dta = _generalService.GenPositionReportByPagination(dtr, obj);
                    return Ok(dta);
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
        [Route("createreport")]
        public IHttpActionResult CreateReport([FromBody] GenPositionReport rpp, int usrID)
        {
            try
            {
                if (rpp != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == usrID)
                    //{
                    int response = _generalService.GenPositionReportInsert(rpp, usrID);

                    return Ok(new { usrID = response });

                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("updatereport")]
        public IHttpActionResult UpdateReport([FromBody] GenPositionReport rpp, int requestID)
        {
            try
            {
                if (rpp != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == requestID)
                    //{
                    int response = _generalService.GenPositionReportUpdate(rpp, requestID);

                    return Ok(new { usrID = response });
                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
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
        #region GenPositionWorkingConditions
        [HttpPost]
        [Route("workingconditions")]
        //  [Authorize]
        public IHttpActionResult GenPositionWorkingConditionByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    GenPosition obj = dtr.GetFilter<GenPosition>();
                    DataTableAdapter dta = _generalService.GenPositionWorkingConditionByPagination(dtr, obj);
                    return Ok(dta);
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
        [Route("createworkingconditions")]
        public IHttpActionResult Createworkingconditions([FromBody] GenPositionWorkingCondition pwc, int usrID)
        {
            try
            {
                if (pwc != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == usrID)
                    //{
                    int response = _generalService.GenPositionWorkingConditionInsert(pwc, usrID);

                    return Ok(new { usrID = response });

                    //}
                    //else
                    //    return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        #endregion
        #region GenPositionIndicator
        [HttpPost]
        [Route("positionindicator_pagination")]
        //  [Authorize]
        public IHttpActionResult GenPositionIndicator_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    GenPositionIndicatorCE obj = dtr.GetFilter<GenPositionIndicatorCE>();
                    DataTableAdapter dta = _generalService.GenPositionIndicatorP(dtr);
                    return Ok(dta);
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
        [Route("POSITIONINDICATOR_SAVE")]
        public IHttpActionResult GenPositionIndicatorSave([FromBody] GenPositionIndicator pwc, int requestID)
        {
            try
            {
                if (pwc != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        int response = _generalService.GenPositionIndicatorSave(pwc);
                        return Ok(new { usrID = response });
                    }
                    else return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion
        #region GenPositionBackground
        [HttpPost]
        [Route("positionbackground")]
        //  [Authorize]
        public IHttpActionResult GenPositionBackgroundByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    GenPosition obj = dtr.GetFilter<GenPosition>();
                    DataTableAdapter dta = _generalService.GenPositionBackgroundByPagination(dtr, obj);
                    return Ok(dta);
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
        [Route("createpositionbackground")]
        public IHttpActionResult CreateGenPositionBackground([FromBody] GenPositionBackground pwc, int usrID)
        {
            try
            {
                if (pwc != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == usrID)
                    {
                        int response = _generalService.GenPositionBackgroundSave(pwc, usrID);

                        return Ok(new { usrID = response });

                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }



        #endregion

        #region Report Excel
        [HttpPost]
        [Route("reportexport")]
        //  [Authorize]
        public HttpResponseMessage GenPositionReportExport(int typepayroll, int typecritic, int typeoption, DateTime datebegin, DateTime dateend)
        {

            try
            {
                GenPositionCE obj = new GenPositionCE();
                obj.TypePayroll = (int)typepayroll;
                obj.TypeCritic = (byte)typecritic;
                obj.TypeLevel = (byte)typeoption;
                obj.DateBegin = datebegin;
                obj.DateEnd = dateend;
                DataTable dta = _generalService.GenPositionsReportExport(obj);

                string report = obj.TypeLevel == 1 ? "REPORTE DE PERSONAL CON CARGO CRITICO" : obj.TypeLevel == 2 ? "REPORTE DE PERSONAL CON CONTIGENCIAS LABORALES" : "REPORTE DE PERSONAL CON AMONESTACIONES";

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dta, report, "Fecha: " + DateTime.Now.ToString("dd/MM/yyyy")).FileStream)
                };

                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Position Massive
        [HttpPost]
        [Route("savePositionMassive")]
        public IHttpActionResult SavePositionMassive([FromBody] GenPositionCE obj, int requestID)
        {
            try
            {
                if (obj != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        obj.UsrCreateID = requestID;
                        DataTable dt = _generalService.GenPosition_SaveMassive(obj);
                        return Ok(dt);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Valores null");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion

        #region StructureDetailByPstID
        [HttpPost]
        [Route("structuredetailbypstid")]
        public IHttpActionResult StructureDetailByPstID(int PstID, int requestID)
        {
            try
            {
                if (PstID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        GenPositionCE dta = _generalService.GenPosition_StructureDetailByPstID(PstID);
                        return Ok(dta);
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
        #endregion

        #region getPositionDescriptionByPstID
        [HttpPost]
        [Route("getPositionDescriptionByPstID")]
        public IHttpActionResult GetPositionDescriptionByPstID(int PstID, int requestID)
        {
            try
            {
                if (PstID > 0 && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                    if (usrCurrent == requestID)
                    {
                        GenPositionCE dta = _generalService.GenPosition_GetPositionDescriptionByPstID(PstID);
                        return Ok(dta);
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
        #endregion

        #region getPositionProfile

        [HttpPost]
        [Route("getPositionProfile")]
        public IHttpActionResult GetPositionProfile(int PstID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID && PstID > 0)
                {
                    return Ok(_generalService.GenPositionProfileCE_PO(PstID));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas o PstID inválido");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion
    }
}