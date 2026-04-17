using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnVacationsDetailExcelCE
    {
        public int ID { get; set; } // VcdID
        public string NOMBRE_Y_APELLIDOS { get; set; } // NtpFullName
        public string DNI { get; set; } // PrsDocumentNumber
        public string TIPO_PLANILLA { get; set; } // TypePayrollName
        public string AREA { get; set; } // AreName
        public string PUESTO { get; set; } // PstName
        public DateTime? FECHA_DE_INGRESO { get; set; } // CtrAdmissionDate
        public DateTime? FECHA_INICIO { get; set; } // VcdDateInit
        public DateTime? FECHA_FIN { get; set; } // VcdDateEnd
        public int? DIAS { get; set; } // VcdDays
        public string ESTADO { get; set; } // VcdStatusName
    }
}
