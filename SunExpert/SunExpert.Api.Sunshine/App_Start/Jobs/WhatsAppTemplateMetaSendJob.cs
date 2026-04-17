using Hangfire;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.General.Domain;
using SunExpert.General.ServiceInterface;
using SunExpert.HumanResource.ServiceInterface;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace SunExpert.Api.Sunshine.App_Start.Jobs
{
    public class WhatsAppTemplateMetaSendJob
    {
        public const string QueueName = "whatsapp-meta";

        private readonly IGeneralService _generalService;
        private readonly IHumanResourceService _humanResourceService;

        public WhatsAppTemplateMetaSendJob(IGeneralService generalService, IHumanResourceService humanResourceService)
        {
            _generalService = generalService;
            _humanResourceService = humanResourceService;
        }

        [AutomaticRetry(Attempts = 3)]
        [Queue(QueueName)]
        public void Process(WhatsAppTemplateMetaSendJobArgs args)
        {
            if (args == null)
                throw new Exception("Argumentos del job inválidos");

            var wppToken = _generalService.GenParameter_Search(new GenParameterFilter
            {
                PrmName = "WhatsAppMetaToken"
            });
            var token = (wppToken?.PrmValue ?? string.Empty).Trim();

            var wppPhoneNumberId = _generalService.GenParameter_Search(new GenParameterFilter
            {
                PrmName = "WhatsAppMetaPhoneNumberId"
            });
            var phoneNumberId = (wppPhoneNumberId?.PrmValue ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(phoneNumberId))
                throw new Exception("Falta configurar WhatsAppMetaToken o WhatsAppMetaPhoneNumberId");

            string endpoint = $"https://graph.facebook.com/v25.0/{phoneNumberId}/messages";

            using (var httpClient = new HttpClient())
            {
                httpClient.Timeout = TimeSpan.FromSeconds(120);
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var graphBody = new
                {
                    messaging_product = "whatsapp",
                    to = args.To,
                    type = "template",
                    template = new
                    {
                        name = args.TemplateName,
                        language = new { code = args.LanguageCode },
                        components = new object[]
                        {
                            new
                            {
                                type = "header",
                                parameters = new object[]
                                {
                                    new { type = "text", parameter_name = "persona", text = args.PersonName ?? string.Empty }
                                }
                            },
                            new
                            {
                                type = "body",
                                parameters = new object[]
                                {
                                    new { type = "text", parameter_name = "date", text = args.DateText ?? string.Empty },
                                    new { type = "text", parameter_name = "hora", text = args.TimeText ?? string.Empty },
                                    new { type = "text", parameter_name = "positions", text = args.Positions ?? string.Empty }
                                }
                            }
                        }
                    }
                };

                var json = JsonConvert.SerializeObject(graphBody);
                var response = httpClient.PostAsync(
                    endpoint,
                    new StringContent(json, Encoding.UTF8, "application/json")
                ).Result;

                if (response.IsSuccessStatusCode)
                {
                    string messageProviderId = null;
                    try
                    {
                        var successBody = response.Content.ReadAsStringAsync().Result;
                        var successObj = JObject.Parse(successBody);
                        messageProviderId = successObj["messages"]?[0]?["id"]?.ToString();
                    }
                    catch { }

                    _humanResourceService.HmnPublicRecruitmentContactEvent_Save(new HmnPublicRecruitmentContactEvent
                    {
                        PmaID = args.PmaID,
                        MrcID = args.MrcID,
                        Channel = 1,
                        Provider = "Meta",
                        TemplateName = args.TemplateName,
                        MessageProviderID = messageProviderId,
                        SendStatus = 1,
                        SentAt = DateTime.Now,
                        SecStatus = 1,
                        UsrCreateID = args.UsrCreateID
                    });

                    return;
                }

                var responseBody = response.Content.ReadAsStringAsync().Result;
                string errorCode = null;
                string errorMessage = responseBody;

                try
                {
                    var errorObj = JObject.Parse(responseBody);
                    errorCode = errorObj["error"]?["code"]?.ToString();
                    errorMessage = errorObj["error"]?["message"]?.ToString() ?? responseBody;
                }
                catch { }

                _humanResourceService.HmnPublicRecruitmentContactEvent_Save(new HmnPublicRecruitmentContactEvent
                {
                    PmaID = args.PmaID,
                    MrcID = args.MrcID,
                    Channel = 1,
                    Provider = "Meta",
                    TemplateName = args.TemplateName,
                    SendStatus = 2,
                    ErrorCode = errorCode,
                    ErrorMessage = (errorMessage ?? string.Empty).Length > 500
                        ? errorMessage.Substring(0, 500)
                        : errorMessage,
                    SentAt = DateTime.Now,
                    SecStatus = 1,
                    UsrCreateID = args.UsrCreateID
                });

                throw new Exception("Error enviando plantilla Meta WhatsApp");
            }
        }

        public static string Enqueue(WhatsAppTemplateMetaSendJobArgs args)
        {
            return BackgroundJob.Enqueue<WhatsAppTemplateMetaSendJob>(QueueName, j => j.Process(args));
        }
    }

    public class WhatsAppTemplateMetaSendJobArgs
    {
        public int PmaID { get; set; }
        public int MrcID { get; set; }
        public int UsrCreateID { get; set; }
        public string To { get; set; }
        public string TemplateName { get; set; }
        public string LanguageCode { get; set; }
        public string DateText { get; set; }
        public string TimeText { get; set; }
        public string PersonName { get; set; }
        public string Positions { get; set; }
    }
}
