using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfHydrothermalTreatmentReportCE
    {

        public DateTime FECHA { get; set; }
        public byte T_TRATAMIENTO { get; set; }
        public int N_PROCESO { get; set; }
        public int N_LOTE { get; set; }
        public int NUM_CANASTA { get; set; }
        public byte POSICION { get; set; }
        public int TANQUE { get; set; }
        public byte LINEA { get; set; }
        //public int TIEMPOTRATAMIENTO { get; set; }
        public DateTime HORA_INGRESO { get; set; }
        public DateTime HORA_SALIDA { get; set; }
        //public string TINICIO { get; set; }
        //public string TFINAL { get; set; }
        public string TIPO_CULTIVO { get; set; }
        //public string CALIBRE { get; set; }
        //public int NJABAS { get; set; }

        public int CAL_5 { get; set; }
        public int CAL_6 { get; set; }
        public int CAL_7 { get; set; }
        public int CAL_8 { get; set; }
        public int CAL_9 { get; set; }
        public int CAL_10 { get; set; }
        public int CAL_11 { get; set; }
        public int CAL_12 { get; set; }
        public int CAL_13 { get; set; }
        public int CAL_14 { get; set; }

        public int TOTAL_JABAS { get; set; }



    }
}
