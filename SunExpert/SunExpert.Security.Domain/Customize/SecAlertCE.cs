using System;

namespace SunExpert.Security.Domain.Customize
{
    public class SecAlertCE
    {
        public int AleID { get; set; }
        public string AleName { get; set; }
        public string AleColor { get; set; }
        public string AleMessage { get; set; }
        public int? UsrID { get; set; }
        public int? DocEntry { get; set; }
        public byte? TypeObject { get; set; }
        public byte? AleStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        //PROPIEDADES DE APROBACIONES
        public int? AtsID { get; set; }
        public DateTime? AtsDateTransaction { get; set; }
        public int? PstID { get; set; }
        public int? PstIDTrigger { get; set; }
        public int? UsrIDTrigger { get; set; }

        public byte? AtsStatus { get; set; }
        public string DocumentNumber { get; set; }
        public string AtsObservation { get; set; }

        //PROPIEDADES DE LA OPERACION 
        public string TrsName { get; set; }
        public string TrsComponentName { get; set; }
        public string TrsTableName { get; set; }
        public byte? TrsPropStatus { get; set; }
        public string TrsPropStatusName { get; set; }
        public string TrsColor { get; set; }
        public string TrsAbbrTable { get; set; }


    }
}
