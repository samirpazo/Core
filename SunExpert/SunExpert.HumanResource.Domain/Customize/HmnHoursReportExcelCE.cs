using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnHoursReportExcelCE
    {
        public int SEMANA { get; set; } // HrtWeek
        public string FECHA { get; set; } // HrtDate
        public string DIA { get; set; } // HrtDay
        public string DNI { get; set; } // HrtDocument
        public string TRABAJADOR { get; set; } // HrtWorker
        public string AREA { get; set; } // HrtArea
        public string ESTADO { get; set; } // HrtStatus
        public string HORARIO { get; set; } // HrtSchedule
        public string FECHA_ENTRADA { get; set; } // HrtDateEntry
        public string HORARIO_ENTRADA { get; set; } // HrtEntryHours
        public string MARCACION_ENTRADA { get; set; } // HrtEntryDialing
        public string FECHA_SALIDA { get; set; } // HrtDateExit
        public string HORARIO_SALIDA { get; set; } // HrtExitHours
        public string MARCACION_SALIDA { get; set; } // HrtExitDialing
        public string HORAS_BRUTO { get; set; } // HrtGrossHours
        public string REFRIGERIO { get; set; } // HrtRefreshment
        public string HORAS_TOTAL { get; set; } // HrtTotalHours
        public string OBSERVACION { get; set; } // HrtObservation

    }
}
