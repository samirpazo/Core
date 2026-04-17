
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using SAPbobsCOM;
using SunExpert.Api.Sunshine.Security;
using SunExpert.Helper.ServiceInterface;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.ServiceInterface;
using System;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api
{
    [Authorize]
    [RoutePrefix("api/account")]
    public class AccountController : BaseApiController
    {
        ISecurityService _securityService;
        //public AccountController(ISecurityService securityService)
        //{
        //    _securityService = securityService;
        //}
        public AccountController(ISecurityService securityService, IGenParameterSystemService parameterService) : base(parameterService)
        {
            _securityService = securityService;
        }

        /// <summary>
        /// Valida que los headers de versión de la aplicación estén presentes
        /// </summary>
        /// <returns>True si los headers están presentes, False si no</returns>
        private bool ValidateAppVersionHeaders()
        {
            try
            {
                var request = HttpContext.Current.Request;
                
                // Verificar que existan los headers principales de versión
                var appVersion = request.Headers["X-App-Version"];
                var appPlatform = request.Headers["X-App-Platform"];
                var appBuild = request.Headers["X-App-Build"];
                var appEnvironment = request.Headers["X-App-Environment"];
                
                // Al menos X-App-Version debe estar presente
                if (string.IsNullOrEmpty(appVersion))
                {
                    return false;
                }
                
                return true;
            }
            catch
            {
                return false;
            }
        }

        [HttpPost]
        [Route("Login")]
        [AllowAnonymous]
        [ValidateRecaptcha]
        public IHttpActionResult GetLogin([FromBody] SecLoginRequestCE loginRequest)
        {
            try
            {
                if (loginRequest != null && !string.IsNullOrEmpty(loginRequest.UsrName) && !string.IsNullOrEmpty(loginRequest.UsrPassword))
                {
                    // TypeLogin = 1: Login normal con usuarios (SecUser)
                    // TypeLogin = 2: Login con colaboradores por DNI (SecCollaborator)
                    // TypeLogin = 3: Login con clientes CRM (SecCustomer)

                    if (loginRequest.TypeLogin == 2)
                    {
                        // Validar headers de versión para TypeLogin = 2 (colaboradores móvil)
                        if (!ValidateAppVersionHeaders())
                        {
                            return BadRequest("Esta versión de la aplicación no es compatible. Por favor, actualice a la versión más reciente.");
                        }

                        // Login de colaboradores por DNI
                        SecApplicationCollaboratorCE collaborator = _securityService.ValidateCollaboratorLogin(loginRequest.UsrName, loginRequest.UsrPassword);

                        if (collaborator != null)
                        {
                            string resulState = "CredentialCorrect";

                            if (collaborator.ColPINChange == 1)
                                resulState = "CredentialRequireChange";

                            collaborator.TypeLogin = loginRequest.TypeLogin;

                            // Crear un SecApplicationUserCE compatible para el token
                            SecApplicationUserCE userForToken = new SecApplicationUserCE
                            {
                                UsrID = collaborator.ColID,
                                UsrName = collaborator.ColDNI,
                                UsrPassword = collaborator.ColPIN,
                                UsrPasswordChange = collaborator.ColPINChange,
                                NtpID = collaborator.NtpID,
                                UsrStatus = collaborator.ColStatus,
                                SecStatus = collaborator.SecStatus,
                                UsrCreateID = collaborator.UsrCreateID,
                                SecCreate = collaborator.SecCreate,
                                ExpirationDate = collaborator.ExpirationDate,
                                UsrUpdateID = collaborator.UsrUpdateID,
                                AreID = collaborator.AreID,
                                SecUpdate = collaborator.SecUpdate,
                                Alerts = collaborator.Alerts,
                                CtrID = collaborator.CtrID,
                                TypeLogin = collaborator.TypeLogin
                            };

                            string token = TokenGenerator.GenerateTokenJwt(userForToken);

                            if (collaborator.StatusCollaborator == 1)
                            {
                                _securityService.ValidateCollaboratorLoginAudit(HttpContext.Current, 2, collaborator, token);
                            }

                            int jwtExpire = int.Parse(ConfigurationManager.AppSettings["JWT_EXPIRE_MINUTES"].ToString());

                            return Ok(new
                            {
                                token = token,
                                tokenRefresh = jwtExpire - 1,
                                user = userForToken, // Devuelve el usuario compatible
                                collaborator = collaborator, // Información específica del colaborador
                                resulstate = resulState,
                                loginType = 2
                            });
                        }
                        else
                        {
                            // Para audit, crear un objeto temporal
                            var tempCollaborator = new SecApplicationCollaboratorCE { ColDNI = loginRequest.UsrName, ColPIN = loginRequest.UsrPassword };
                            _securityService.ValidateCollaboratorLoginAudit(HttpContext.Current, 1, tempCollaborator, "");

                            return BadRequest("Credenciales Incorrectas");
                        }
                    }
                    else if (loginRequest.TypeLogin == 3)
                    {

                        SecApplicationCustomerCE customer = _securityService.ValidateCustomerLogin(loginRequest.UsrName, loginRequest.UsrPassword);

                        if (customer != null)
                        {
                            string resulState = "CredentialCorrect";

                            if (customer.CusPasswordChange == 1)
                                resulState = "CredentialRequireChange";

                            customer.TypeLogin = loginRequest.TypeLogin;

                            // Crear un SecApplicationUserCE compatible para el token
                            SecApplicationUserCE userForToken = new SecApplicationUserCE
                            {
                                UsrID = customer.CusID,
                                UsrName = customer.CusName,
                                UsrPassword = customer.CusPassword,
                                UsrPasswordChange = customer.CusPasswordChange,
                                NtpID = customer.NtpID,
                                UsrStatus = customer.CusStatus,
                                SecStatus = customer.SecStatus,
                                UsrCreateID = customer.UsrCreateID,
                                SecCreate = customer.SecCreate,
                                ExpirationDate = customer.ExpirationDate,
                                UsrUpdateID = customer.UsrUpdateID,
                                AreID = customer.AreID,
                                SecUpdate = customer.SecUpdate,
                                Alerts = customer.Alerts,
                                CtrID = customer.CtrID,
                                TypeLogin = customer.TypeLogin,
                                CardCode = customer.CardCode
                            };

                            string token = TokenGenerator.GenerateTokenJwt(userForToken);

                            if (customer.StatusCustomer == 1)
                            {
                                _securityService.ValidateCustomerLoginAudit(HttpContext.Current, 3, customer, token);
                            }

                            int jwtExpire = int.Parse(ConfigurationManager.AppSettings["JWT_EXPIRE_MINUTES"].ToString());

                            return Ok(new
                            {
                                token = token,
                                tokenRefresh = jwtExpire - 1,
                                user = userForToken, // Devuelve el usuario compatible
                                customer = customer, // Información específica del colaborador
                                resulstate = resulState,
                                loginType = 2
                            });
                        }
                        else
                        {
                            // Para audit, crear un objeto temporal
                            var tempCollaborator = new SecApplicationCustomerCE { CusName = loginRequest.UsrName, CusPassword = loginRequest.UsrPassword };
                            _securityService.ValidateCustomerLoginAudit(HttpContext.Current, 3, tempCollaborator, "");

                            return BadRequest("Credenciales Incorrectas");
                        }
                    }
                    else
                    {
                        // Login normal de usuarios
                        SecApplicationUserCE usr = _securityService.ValidateLogin(loginRequest.UsrName, loginRequest.UsrPassword);

                        if (usr != null)
                        {
                            string resulState = "CredentialCorrect";

                            if (usr.UsrPasswordChange == 1)
                                resulState = "CredentialRequireChange";

                            string token = TokenGenerator.GenerateTokenJwt(usr);

                            _securityService.ValidateLoginAudit(HttpContext.Current, 2, usr, token);

                            int jwtExpire = int.Parse(ConfigurationManager.AppSettings["JWT_EXPIRE_MINUTES"].ToString());

                            return Ok(new
                            {
                                token = token,
                                tokenRefresh = jwtExpire - 1,
                                user = usr,
                                resulstate = resulState,
                                loginType = 1
                            });
                        }
                        else
                        {
                            var tempUser = new SecApplicationUserCE { UsrName = loginRequest.UsrName, UsrPassword = loginRequest.UsrPassword };
                            _securityService.ValidateLoginAudit(HttpContext.Current, 1, tempUser, "");

                            return BadRequest("Credenciales Incorrectas");
                        }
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

        [Route("RefreshToken")]
        public IHttpActionResult GetRefreshToken(int requestID)
        {
            try
            {
                if (requestID > 0)
                {
                    SecApplicationUserCE usr = base.GetCurrentUser(HttpContext.Current);

                    if (usr != null && usr.UsrID == requestID)
                    {
                        string token = TokenGenerator.GenerateTokenJwt(usr);

                        _securityService.ValidateLoginAudit(HttpContext.Current, 4, usr, token);

                        return Ok(new
                        {
                            token = token,
                        });
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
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
        [Route("Logout")]
        public IHttpActionResult Logout([FromBody] SecApplicationUserCE usr)
        {
            try
            {
                string token;
                TokenGenerator.TryRetrieveToken(HttpContext.Current.Request, out token);

                _securityService.ValidateLoginAudit(HttpContext.Current, 3, usr, token);

                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.GetBaseException().Message);
            }
        }

        [HttpPost]
        [Route("ApplicationChangePassword")]
        public IHttpActionResult SetChangePassword([FromBody] SecUser usr, int requestID)
        {
            try
            {
                if (usr != null && usr.UsrPassword.Length > 0 && requestID > 0)
                {
                    int usrID = base.GetCurrentUserId(HttpContext.Current);

                    if (requestID == usrID && usr.UsrID == usrID) //&& verifica si es change password
                    {
                        usr.UsrPasswordChange = 0;

                        _securityService.SecUserUpdate(usr, requestID);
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

        [HttpGet]
        [Route("ApplicationUserInitialize")]
        public IHttpActionResult GetUserInitialize(int usrID, bool showMobile = false)
        {
            try
            {
                if (usrID > 0)
                {
                    int usrIDCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrIDCurrent > 0 && usrIDCurrent == usrID)
                    {
                        try
                        {
                            var obj = _securityService.GetApplicationUserInitialize(usrID, showMobile);

                            return Ok(obj);
                        }
                        catch (Exception e)
                        {
                            return BadRequest(e.Message);
                        }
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

        [HttpGet]
        [Route("ApplicationCollaboratorInitialize")]
        public IHttpActionResult GetCollaboratorInitialize(int colID)
        {
            try
            {
                if (colID > 0)
                {
                    int usrIDCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrIDCurrent > 0 && usrIDCurrent == colID)
                    {
                        try
                        {
                            var obj = _securityService.GetApplicationCollaboratorInitialize(colID);

                            return Ok(obj);
                        }
                        catch (Exception e)
                        {
                            return BadRequest(e.Message);
                        }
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

        [HttpGet]
        [Route("ApplicationUserOptionAllow")]
        public IHttpActionResult GetApplicationUserOptionAllow(string optCode, int usrID, int requestID)
        {
            try
            {
                if (optCode.Length > 0 && usrID > 0)
                {

                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent > 0 && usrCurrent == requestID)
                    {
                        try
                        {
                            //Traer Permisos 
                            SecApplicationUserOptionAllowCE obj = _securityService.GetApplicationUserOptionAllow(optCode, usrID);

                            return Ok(obj);
                        }
                        catch (Exception e)
                        {
                            return BadRequest(e.Message);
                        }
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

        [HttpGet]
        [Route("ApplicationVerifiedCollaborator")]
        [AllowAnonymous]
        public IHttpActionResult GetApplicationVerifiedCollaborator(string dni)
        {
            try
            {
                // Validar headers de versión para endpoint de registro de colaboradores
                if (!ValidateAppVersionHeaders())
                {
                    return BadRequest("Esta versión de la aplicación no es compatible. Por favor, actualice a la versión más reciente.");
                }

                var result = _securityService.GetVerifiedCollaborator(dni);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("ApplicationVerifiedCollaboratorRegister")]
        [AllowAnonymous]
        public IHttpActionResult GetApplicationVerifiedCollaboratorRegister(string dni)
        {
            try
            {
                // Validar headers de versión para endpoint de registro de colaboradores
                if (!ValidateAppVersionHeaders())
                {
                    return BadRequest("Esta versión de la aplicación no es compatible. Por favor, actualice a la versión más reciente.");
                }
                
                var result = _securityService.GetApplicationVerifiedCollaboratorRegister(dni);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("ApplicationCollaboratorRegister")]
        [AllowAnonymous]
        public IHttpActionResult ApplicationCollaboratorRegister(SecApplicationCollaboratorRegister obj)
        {
            try
            {
                // Validar headers de versión para endpoint de registro de colaboradores
                if (!ValidateAppVersionHeaders())
                {
                    return BadRequest("Esta versión de la aplicación no es compatible. Por favor, actualice a la versión más reciente.");
                }
                
                _securityService.ApplicationCollaboratorRegister(obj);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }

        [HttpPost]
        [Route("ApplicationValidateContractCode")]
        [AllowAnonymous]
        public IHttpActionResult ApplicationValidateContractCode(SecApplicationValidateContractCode obj)
        {
            try
            {
                var result = _securityService.ApplicationValidateContractCode(obj);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("ApplicationValidateVersionCheck")]
        [AllowAnonymous]
        public IHttpActionResult ApplicationValidateVersionCheck(SecApplicationValidateVersionCheck obj)
        {
            try
            {
                var result = _securityService.ApplicationValidateVersionCheck(obj);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("ApplicationValidateMaintenance")]
        [AllowAnonymous]
        public IHttpActionResult ApplicationValidateMaintenance()
        {
            try
            {
                var result = _securityService.ApplicationValidateMaintenance();
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("validate-utilities")]
        [AllowAnonymous]
        public IHttpActionResult SecValidateUtilities(SecValidateUtilities obj)
        {
            try
            {
                var result = _securityService.SecValidateUtilities(obj);

                if (result != null && result.PrsID > 0)
                {
                    // ANTIGRAVITY JWT
                    SecApplicationUserCE userForToken = new SecApplicationUserCE
                    {
                        UsrID = result.PrsID,
                        UsrName = result.PrsDocumentNumber,
                        TypeLogin = 4 // Tipo de login reservado para utilidades web
                    };

                    result.Token = TokenGenerator.GenerateTokenJwt(userForToken);
                }

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("register-utilities-detail")]
        [Authorize]
        public IHttpActionResult SecUtilitiesRegistration_S(SecUtilitiesRegistration obj)
        {
            try
            {
                int currentUserId = base.GetCurrentUserId(HttpContext.Current);

                // Validamos que el Token JWT original coincida estrictamente con la persona editada
                if (currentUserId > 0 && obj != null && currentUserId != obj.PrsID)
                {
                    return BadRequest("Acceso denegado: El token de sesión no pertenece a la cuenta a modificar.");
                }

                var result = _securityService.SecUtilitiesRegistration_S(obj);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("validate-acceptance-token")]
        [AllowAnonymous]
        public IHttpActionResult ValidateAcceptanceToken([FromBody] AcceptanceTokenRequestCE request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Token))
                {
                    return BadRequest("Token de aceptación inválido.");
                }

                var result = _securityService.GetRegistrationByToken(request.Token);

                if (result != null && result.PrsID > 0)
                {
                    // ANTIGRAVITY JWT
                    SecApplicationUserCE userForToken = new SecApplicationUserCE
                    {
                        UsrID = result.PrsID,
                        UsrName = result.PrsDocumentNumber,
                        TypeLogin = 4 // Tipo de login reservado para utilidades web
                    };

                    result.Token = TokenGenerator.GenerateTokenJwt(userForToken);
                }

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
