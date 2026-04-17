using Newtonsoft.Json.Linq;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;


namespace SunExpert.Api.Sunshine.Api.General
{
    [Authorize]
    [RoutePrefix("api/generic")]
    public class GenGenericTypeController : BaseApiController
    {
        // GET: GenGenericType   
        IGeneralService _generalService;
        // GET: Definition
        public GenGenericTypeController(IGeneralService generalService)
        {
            _generalService = generalService;
        }

        [HttpPost]
        [Route("convertexcel")]
        public HttpResponseMessage GenConvertExcel(List<JObject> respListDetail, int requestID)
        {
            try
            {
                DataTable dt = null;
                string fileName = "";
                string filter = "";

                if (requestID > 0)
                {
                    dt = CrystalHelper.ConvertJObjectListToDataTable(respListDetail);

                    fileName = "Reporte Excel";
                    filter = "";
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
                throw ex.GetBaseException();
            }
        }

        [HttpPost]
        [Route("transaction")]
        public IHttpActionResult GenGenericType_Trnsaction(int requestID, string search)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenTransaction(search);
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
        [Route("articlesgroup")]
        public IHttpActionResult GenGenericType_ArticlesGroup(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenGenericType_ArticlesGroup();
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
        //ingrid - busqueda por rubro
        [HttpPost]
        [Route("articlesitems")]
        public IHttpActionResult GenGenericType_ArticlesItems(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenGenericType_ArticlesItems();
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
        // fin ingrid - busqueda por rubro
        [HttpPost]
        [Route("companycomponents")]
        public IHttpActionResult GenCompanyComponent(int SisID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenCompanyComponent(SisID);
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
        [Route("companySystem")]
        public IHttpActionResult GenCompanySystem(int SitID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenCompanySystem(SitID);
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
        [Route("GenCompanySituation")]
        public IHttpActionResult GenCompanySituation(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenCompanySituation();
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
        [Route("Projects")]
        public IHttpActionResult GenProjects(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenProjects();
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

        //FILTRO SELECT DE CAMPAÑAS
        [HttpPost]
        [Route("campaigns")]
        public IHttpActionResult Gecampaigns(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenCampaigns();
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
        [Route("campaignsSe")]
        public IHttpActionResult GecampaignsSe(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenCampaignsSe();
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
        [Route("campaignsArea")]
        public IHttpActionResult GecampaignsArea(int requestID, byte TypeArea, byte TypeCultive)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenCampaignsArea(TypeArea, TypeCultive);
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
        //FILTRO SELECT DE LINEAS DE NEGOCIO
        [HttpPost]
        [Route("businesslineSearch")]
        public IHttpActionResult GenSearchBusinessLine(string search, int CceID, int requestID, int AllLine)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    var filter = new GenGenericTypeFilterCE();
                    filter.CceID = CceID;
                    filter.GenDescription = search;
                    filter.RequestID = requestID;
                    filter.AllLine = AllLine;
                    List<GenGenericTypeCE> list = _generalService.GenSearchBusinessLine(filter);
                    return Ok(list);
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
        [Route("AreasSearch")]
        public IHttpActionResult GenSearchArea(byte TypeArea, string search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenSearchArea(TypeArea, search);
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
        [Route("AreasSCire")]
        public IHttpActionResult GenAreaScire(string search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenAreaScire(search);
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
        [Route("PositionSearch")]
        public IHttpActionResult GenSearchPosition(string search, int requestID, int AreID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenSearchPosition(search,AreID);
                    return Ok(list);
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
        [Route("zones")]
        public IHttpActionResult GenZones(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenZone();
                    return Ok(list);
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
        [Route("nationality")]
        public IHttpActionResult GenNationality(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenNationality();
                    return Ok(list);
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
        [Route("department")]
        public IHttpActionResult GenDepartment(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenDepartment();
                    return Ok(list);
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
        [Route("district")]
        public IHttpActionResult GenDistrict(string DistrictUbigeo, int requestID, string SearchText)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenDistrict(DistrictUbigeo, SearchText);
                    return Ok(list);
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
        [Route("province")]
        public IHttpActionResult GenProvince(string DepartmentUbigeo, int requestID, string SearchText)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenProvince(DepartmentUbigeo, SearchText);
                    return Ok(list);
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
        [Route("CenterCostSearch")]
        public IHttpActionResult GenSearchCenterCost(string search, byte TypeCost, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenSearchCenterCost(search, TypeCost);
                    return Ok(list);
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
        [Route("PropertySettings")]
        public IHttpActionResult GenPropertySettings(string search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenPropertySettings(search);
                    return Ok(list);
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
        [Route("propertysettingstables")]
        public IHttpActionResult GenPropertySettingsTable(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenPropertySettingsTables();
                    return Ok(list);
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
        [Route("propertysettingsvalues")]
        public IHttpActionResult GenPropertySettingsValues(string search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenPropertySettingsParameters(search);
                    return Ok(list);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }
        #region Location
        [HttpPost]
        [Route("location")]
        public IHttpActionResult GenLocationPrimary(string search, int requestID, bool isPrimary)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenLocation(isPrimary, search);
                    return Ok(list);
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
        [Route("locationsecondary")]
        public IHttpActionResult GenLocationSecondary(string search, int requestID, bool isPrimary)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenLocation(isPrimary, search);
                    return Ok(list);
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
        [Route("AssignedProject")]
        public IHttpActionResult GenAssignedProject(int TkpID, string search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    List<GenGenericTypeCE> list = _generalService.GenAssignedProject(TkpID, search);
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
        [Route("convertexcelwithtypes")]
        public HttpResponseMessage GenConvertExcelWithType([FromBody] ExcelExportRequest request)
        {
            try
            {
                // Llama a la nueva función de conversión que usa los encabezados
                DataTable dt = CrystalHelper.ConvertJObjectListToDataTable(request.Data, request.Headers);

                string fileName = "Reporte Excel";
                string filter = "";

                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }

        [HttpPost]
        [Route("campaignDates")]
        public IHttpActionResult GenCampaignDates(int CmpID, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    GenCampaignDatesCE data = _generalService.GenCampaignDates(CmpID);
                    return Ok(data);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}