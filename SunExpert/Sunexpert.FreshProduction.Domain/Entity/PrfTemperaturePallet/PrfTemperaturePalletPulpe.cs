using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfTemperaturePalletPulpe
    {
        public int CodID { get; set; }
        public int CocID { get; set; }
        public int PltID { get; set; }
        public decimal CodTempPulpe01 { get; set; }
        public decimal CodTempPulpe02 { get; set; }
        public decimal CodTempPulpe03 { get; set; }
        public decimal CodTempPulpe04 { get; set; }
        public string CodObservation { get; set; }
        public TimeSpan CodHour { get; set; }
        public DateTime? CodDate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }



        //public decimal CodTemperaturePulpe { get; set; }
        //public decimal CodTemperatureEmviroment { get; set; }


    }
}
