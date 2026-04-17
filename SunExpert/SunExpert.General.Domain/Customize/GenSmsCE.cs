using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.General.Domain.Customize
{
    public class GenSmsCE
    {
        public string phoneNumber { get; set; }
        public string message { get; set; }

    }

    public class GenWhatsappCE
    {
        public string number { get; set; }
        public string message { get; set; }
    }

    public class GenWhatsappTemplateCE
    {
        public string number { get; set; }
        public string templateId { get; set; }
        public Dictionary<string, string> paramsValues { get; set; }
    }

    public class GenWhatsappMediaCE
    {
        public string number { get; set; }
        public string caption { get; set; }
        public byte[] fileBytes { get; set; }
        public string fileName { get; set; }
        public string mimetype { get; set; }
    }
}