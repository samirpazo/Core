using Newtonsoft.Json.Linq;
using SunExpert.Helper.Domain.Customize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SunExpert.General.Domain.Customize
{
    public class ExcelExportRequest
    {
        public List<JObject> Data { get; set; }
        public List<ExcelHeader> Headers { get; set; }
    }
}
