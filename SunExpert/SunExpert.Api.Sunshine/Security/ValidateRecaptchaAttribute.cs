using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace SunExpert.Api.Sunshine.Security
{
    public class ValidateRecaptchaAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            try
            {
                string recaptchaEnabled = System.Configuration.ConfigurationManager.AppSettings["RecaptchaEnabled"];
                if (recaptchaEnabled == "0" || recaptchaEnabled?.ToLower() == "false")
                {
                    base.OnActionExecuting(actionContext);
                    return;
                }

                string captchaToken = string.Empty;

                if (actionContext.Request.Headers.Contains("X-Recaptcha-Token"))
                {
                    var tokenValues = actionContext.Request.Headers.GetValues("X-Recaptcha-Token");
                    var enumerator = tokenValues.GetEnumerator();
                    if (enumerator.MoveNext())
                    {
                        captchaToken = enumerator.Current;
                    }
                }

                if (string.IsNullOrEmpty(captchaToken))
                {
                    // Si permites que pase sin token en desarrollo, puedes comentar esto o evaluar una llave maestra
                    actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token de reCAPTCHA obligatorio no proporcionado en la cabecera.");
                    return;
                }

                string secretKey = System.Configuration.ConfigurationManager.AppSettings["RecaptchaSecretKeyV3"];

                if (string.IsNullOrEmpty(secretKey))
                {
                    actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Configuración de reCAPTCHA faltante en el servidor.");
                    return;
                }

                using (var client = new HttpClient())
                {
                    var values = new Dictionary<string, string>
                    {
                        { "secret", secretKey },
                        { "response", captchaToken }
                    };

                    var content = new FormUrlEncodedContent(values);
                    var response = client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var responseString = response.Content.ReadAsStringAsync().Result;
                        dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(responseString);

                        if (result.success == true)
                        {
                            double score = result.score != null ? (double)result.score : 0;
                            if (score < 0.5)
                            {
                                actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Comportamiento sospechoso (Score bajo de reCAPTCHA).");
                                return;
                            }
                        }
                        else
                        {
                            actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Validación reCAPTCHA fallida.");
                            return;
                        }
                    }
                    else
                    {
                        actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Error de comunicación con reCAPTCHA.");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Excepción al validar reCAPTCHA: " + ex.Message);
                return;
            }

            base.OnActionExecuting(actionContext);
        }
    }
}
