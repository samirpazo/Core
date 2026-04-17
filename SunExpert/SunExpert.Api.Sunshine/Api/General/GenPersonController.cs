using Newtonsoft.Json.Linq;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Service;
using SunExpert.General.ServiceInterface;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;


namespace SunExpert.Api.Sunshine.Api.General
{
    [RoutePrefix("api/person")]
    public class GenPersonController : BaseApiController
    {
        // GET: GenPerson
        IGeneralService _generalService;
        public GenPersonController()
        {
            _generalService = new GeneralService();
        }
        #region GenPerson
        [HttpPost]
        [Route("persons")]
        //  [Authorize]
        public IHttpActionResult GenPersonByPagination([FromBody] DataTableRequest dtr)
        {
            try
            {
                if (dtr != null)
                {
                    GenPerson obj = dtr.GetFilter<GenPerson>();
                    DataTableAdapter dta = _generalService.GenPersonByPagination(dtr, obj.TypePerson, obj.SecStatus);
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
        [Route("personsearch")]
        //  [Authorize]
        public IHttpActionResult GenPersonCE(GenPersonCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    GenPersonCE dta = _generalService.GenPersonCE(obj);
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
        [Route("personatusearch")]
        //  [Authorize]
        public IHttpActionResult GenPersonNaturaCE(GenPersonCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    GenPersonCE dta = _generalService.GenPersonNaturaCE(obj);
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
        [Route("naturalpersonr")]
        //  [Authorize]
        public IHttpActionResult GenNaturalPersonCEDocument(string document, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    GenNaturalPersonCE dta = _generalService.GenNaturalPersonCEDocument(document);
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
        [Route("personByID")]
        public IHttpActionResult GenPersonByID(int PrsID, byte typePerson, int requestID)
        {
            try
            {
                GenPersonCE obj = new GenPersonCE(); obj.PrsID = PrsID;
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    if (typePerson == 1)
                    {
                        GenNaturalPersonCE dta = _generalService.GenNaturalPersonCEByID(obj);
                        return Ok(dta);
                    }
                    else
                    {
                        GenJuridicPersonCE dta = _generalService.GenJuridicPersonCEByID(obj);
                        return Ok(dta);
                    }
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpGet]
        [Route("naturalperson")]
        public IHttpActionResult GetNaturalPerson(int id)
        {
            try
            {
                GenPersonCE obj = new GenPersonCE { PrsID = id };
                GenNaturalPersonCE dta = _generalService.GenNaturalPersonCEByID(obj);
                GenPersonCE pre = new GenPersonCE { WkrID = dta.WkrID.HasValue ? dta.WkrID.Value : 0 };
                GenPersonCE per = _generalService.GenPersonCEByWorker(pre);

                return Ok(per);
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        #endregion

        #region GenNaturalPerson
        [HttpPost]
        [Route("genPersonS")]
        public IHttpActionResult GenNaturalPersonS(int PrsID, byte TypePerson, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                GenPersonCE p = new GenPersonCE(); p.PrsID = PrsID; p.TypePerson = TypePerson;
                if (usrCurrent == requestID)
                    if (TypePerson == 1) return Ok(_generalService.GenNaturalPersonCEByID(p));
                    else return Ok(_generalService.GenJuridicPersonCEByID(p));
                else return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }

        }


        [HttpPost]
        [Route("create")]
        public IHttpActionResult CreateNaturalPerson([FromBody] GenNaturalPerson prs, int usrID)
        {
            try
            {
                if (prs != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == usrID)
                    //{
                    int response = _generalService.GenNaturalPersonInsert(prs, usrID);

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
                return BadRequest(e.GetBaseException().Message);
            }

        }
        [HttpPost]
        [Route("update")]
        public IHttpActionResult UpdateNaturalPerson([FromBody] GenNaturalPerson prs, int requestID)
        {
            try
            {
                if (prs != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == requestID)
                    //{
                    int response = _generalService.GenNaturalPersonUpdate(prs, requestID);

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
        #endregion

        #region GenNaturalPersonDriver
        [HttpPost]
        [Route("naturalpersondriver")]
        //  [Authorize]
        public IHttpActionResult GenNaturalPersonDriver(GenNaturalPersonDriverCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    obj = _generalService.GenNaturalPersonDriverCEByNaturalPerson(obj);
                    return Ok(obj);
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

        #region GenJuridicPerson
        [HttpPost]
        [Route("createjuridic")]
        public IHttpActionResult CreateJuridicPerson([FromBody] GenJuridicPerson jrp, int usrID)
        {
            try
            {
                if (jrp != null && usrID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == usrID)
                    //{
                    int response = _generalService.GenJuridicPersonInsert(jrp, usrID);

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
                return BadRequest(e.GetBaseException().Message);
            }

        }
        [HttpPost]
        [Route("updatejuridic")]
        public IHttpActionResult UpdateJuridicPerson([FromBody] GenJuridicPerson jrp, int requestID)
        {
            try
            {
                if (jrp != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    //if (usrCurrent == requestID)
                    //{
                    int response = _generalService.GenJuridicPersonUpdate(jrp, requestID);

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
        #endregion

        // Consulta RENIEC (Decolecta) por DNI para autocompletar nombres/apellidos cuando no existe en BD
        [HttpGet]
        [Route("reniec")]
        public async System.Threading.Tasks.Task<IHttpActionResult> GetReniecByDni(string document, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    if (string.IsNullOrWhiteSpace(document))
                        return BadRequest("Documento requerido");

                    // Determinar qué token usar según el día del mes
                    string parameterName = GetTokenParameterNameByDate();

                    GenParameterFilter obj = new GenParameterFilter();
                    obj.PrmName = parameterName;

                    GenParameterCE prm = _generalService.GenParameter_Search(obj);
                    if (prm == null)
                        throw new Exception($"parametro: {parameterName} no definido o caducado");
                    var apiKey = prm.PrmValue;


                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri("https://api.decolecta.com");
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                        var response = await client.GetAsync($"/v1/reniec/dni?numero={document}");
                        if (!response.IsSuccessStatusCode)
                        {
                            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                                return BadRequest("No se encontró información para el DNI proporcionado.");
                            else
                                return BadRequest($"Error al consultar RENIEC: {response.ReasonPhrase}");
                        }

                        var json = await response.Content.ReadAsStringAsync();
                        var obj2 = JObject.Parse(json);

                        if ((string)obj2["first_name"] == null)
                            return BadRequest("No se encontró información para el DNI proporcionado.");

                        var result = new
                        {
                            first_name = (string)obj2["first_name"],
                            first_last_name = (string)obj2["first_last_name"],
                            second_last_name = (string)obj2["second_last_name"],
                            full_name = (string)obj2["full_name"],
                            document_number = (string)obj2["document_number"]
                        };

                        return Ok(result);
                    }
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
        [Route("telephone/save")]
        public IHttpActionResult SavePersonTelephone(GenPersonTelephone obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    int ppnID = _generalService.GenPersonTelephoneInsert(obj, usrCurrent);
                    return Ok(ppnID);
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
        [Route("email/save")]
        public IHttpActionResult SavePersonEmail(GenPersonEmail obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    int pemID = _generalService.GenPersonEmailInsert(obj, usrCurrent);
                    return Ok(pemID);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        private string GetTokenParameterNameByDate()
        {

            var DbUse = ConfigurationManager.AppSettings["CONNECTION_DB"];
            if (DbUse == "SUNEXPERT")
            {
                int currentDay = DateTime.Now.Day;

                if (currentDay >= 1 && currentDay <= 8)
                    return "DecolectaReniecApiKey-Token1";
                else if (currentDay >= 9 && currentDay <= 16)
                    return "DecolectaReniecApiKey-Token2";
                else if (currentDay >= 17 && currentDay <= 24)
                    return "DecolectaReniecApiKey-Token3";
                else // 25 al final del mes
                    return "DecolectaReniecApiKey-Token4";
            }
            else
            {
                return "DecolectaReniecApiKey-Token4";
            }
        }

        [HttpPost]
        [Route("listPerson")]
        public IHttpActionResult Person_List(int PrsID, string Search, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<GenPersonListCE> dta = _generalService.Person_List(PrsID, Search);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}