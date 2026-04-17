using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public class HmnContractReportUnloadExcelCE
    {
        public int? ID_CONTRATO { get; set; }
        public string DNI { get; set; }
        public string NOMBRE_TRABAJADOR { get; set; }
        public string AREA { get; set; }
        public string CARGO { get; set; }
        public string FECHA_INICIO { get; set; }
        public string FECHA_FIN { get; set; }
        public string FECHA_CESE { get; set; }
    }
}
