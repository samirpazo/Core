using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Management.Domain.Customize
{
    public class MngEmailCE
    {
        public string Subject { get; set; }
        public string BodyMail { get; set; }
        public string EmailTo { get; set; }
        public string AttachmentBytes { get; set; }
        public string NameFile { get; set; }
    }
}
