using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasReceptionSurveillanceFilter
    {

        public string HvsID { get; set; }
        public int? cTypeServiceID { get; set; }
        public DateTime? cDateInitial { get; set; }
        public DateTime? cDateFin { get; set; }
        public int? cState { get; set; }
        public int? cDestiny { get; set; }
        public string cFundoMaquiladorID { get; set; }
        public string cLocationID { get; set; }

        public byte? filterAll { get; set; }
        public int? TcrID { get; set; }
        public string TptEnrollment { get; set; }
        public int? FrmID { get; set; }
        public string searchText { get; set; }  
    }
}
