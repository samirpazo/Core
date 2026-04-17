using System.Collections.Generic;

namespace SunExpert.General.Domain.Customize
{
    public class GenWhatsAppTemplateApplicantCE
    {
        public int pmaID { get; set; }
        public int mrcID { get; set; }
        public string phoneNumber { get; set; }
        public string personName { get; set; }
        public string positions { get; set; }
    }

    public class GenWhatsAppTemplateSendCE
    {
        public string templateName { get; set; }
        public string languageCode { get; set; }
        public string dateText { get; set; }
        public string timeText { get; set; }
        public List<GenWhatsAppTemplateApplicantCE> applicants { get; set; }
    }
}