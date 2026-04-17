using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfTemperaturePalletPulpeCE
    {
        public int CodID { get; set; }
        public int? ChaID { get; set; }
        public string PltID { get; set; }
        public decimal? CodTemperaturePulpe { get; set; }
        public decimal? CodTempPulpe01 { get; set; }
        public decimal? CodTempPulpe02 { get; set; }
        public decimal? CodTempPulpe03 { get; set; }
        public decimal? CodTempPulpe04 { get; set; }
        public decimal CodTemperatureEmviroment { get; set; }
        public string CodObservations { get; set; }
        public TimeSpan CodHour { get; set; }
        public DateTime CodDate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
