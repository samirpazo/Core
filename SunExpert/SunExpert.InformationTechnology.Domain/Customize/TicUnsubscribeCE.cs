using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicUnsubscribeCE
    {
        public int UsbID { get; set; }
        public int NtpID { get; set; }
        public int CtrID { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string UsbSunExpert { get; set; }
        public string UsbSigrehu { get; set; }
        public string UsbSAP { get; set; }
        public string UsbScire { get; set; }
        public string UsbWindows { get; set; }
        public string UsbEmail { get; set; }
        public string UsbAriSunshine { get; set; }
        public string UsbSunshineCRM { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
