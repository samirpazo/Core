using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPaymentRecord
    {
        public int PymID { get; set; }
        public int RcsGngID { get; set; }
        public int HvsID { get; set; }
        public DateTime ScheduleDate { get; set; }
        public string VehID { get; set; }
        public string VehPlate { get; set; }
        public int PymWeek { get; set; }
        public int PymYear { get; set; }
        public byte PymTypeTransport { get; set; }
        public byte PymLocalityID { get; set; }
        public int PymZoneID { get; set; }
        public int? PymZoneKM { get; set; }
        public byte PymDestinationID { get; set; }
        public decimal PymUnitPriceFruta { get; set; }
        public decimal PymUnitPriceMaterial { get; set; }
        public decimal PymUnitExtraAmount { get; set; }
        public decimal PymTransshipmentAmount { get; set; }
        public int PymTransshipmentRounds { get; set; }
        public int PymExtraJabas { get; set; }
        public int PymRounds { get; set; }
        public decimal PymSubTotal { get; set; }
        public decimal PymTotalPaid { get; set; }
        public byte? PymTypeBaler { get; set; } //Empacadora
        public byte PymState { get; set; }
        public string PymNotes { get; set; }
        public int? OrdID { get; set; }
        public int? OddID { get; set; }
        public string PymFilename { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}