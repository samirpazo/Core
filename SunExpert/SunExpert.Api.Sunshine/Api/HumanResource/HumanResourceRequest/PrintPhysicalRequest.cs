using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SunExpert.Api.Sunshine.Api.HumanResource.HumanResourceRequest
{
    public class PrintPhysicalRequest
    {
        public List<FotocheckCard> Cards { get; set; }
        public string PrinterName { get; set; }
    }
    public class FotocheckCard
    {
        public string PrsDocumentNumber { get; set; }
        public string FrontImage { get; set; } // Base64 BMP
        public string BackImage { get; set; }  // Base64 BMP
    }
}
