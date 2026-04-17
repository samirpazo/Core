using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPaymentFilter
    {
        public byte? TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public byte? TypeDestination { get; set; }
        public DateTime? cDateInitial { get; set; }
        public DateTime? cDateFin { get; set; }
        public byte xCheckPlate { get; set; }
        public string TptEnrollment { get; set; }
        public byte? TypeLoad { get; set; }
        public int? cWeek { get; set; }
        public int? TypeZonLocationID { get; set; }
        public int? ZonID { get; set; }
        public string Search { get; set; }

        public int cStatePayment { get; set; } //Estado de Pago = Facturado y/o Por Facturar
                                               //public int cCampaning { get; set; }

    }
}
