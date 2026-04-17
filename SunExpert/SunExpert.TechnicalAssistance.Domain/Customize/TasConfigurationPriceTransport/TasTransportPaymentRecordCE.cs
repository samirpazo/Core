using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPaymentRecordCE
    {
        public int PymID { get; set; }
        public int RcsGngID { get; set; }
        public int HvsID { get; set; }
        public DateTime ScheduleDate { get; set; }
        public int PymWeek { get; set; }
        public int PymYear { get; set; }
        public string VehID { get; set; }
        public string VehPlate { get; set; }
        public byte? TypeVehicle { get; set; }
        public string TypeVehicleName { get; set; }
        public byte? TypeVehicleBrand { get; set; }
        public string TypeVehicleBrandName { get; set; }
        public string RUC { get; set; }
        public string BusinessName { get; set; }
        public int? Capacity { get; set; }
        public int? CapacityMin { get; set; }
        public int? CapacityMax { get; set; }
        public byte PymLocalityID { get; set; }
        public byte PymTypeTransport { get; set; }
        public string PymLocalityName { get; set; }
        public int PymZoneID { get; set; }
        public string PymZoneName { get; set; }
        public string PymReferralGuide { get; set; }
        public int? PymZoneKM { get; set; }
        public byte PymDestinationID { get; set; }
        public string PymDestinationName { get; set; }
        public decimal PymUnitPriceFruta { get; set; }
        public decimal PymUnitPriceMaterial { get; set; }
        public decimal PymUnitExtraAmount { get; set; }
        public decimal PymTransshipmentAmount { get; set; }
        public int PymExtraJabas { get; set; }
        public int PymTransshipmentRounds { get; set; }
        public int PymRounds { get; set; }
        public decimal PymSubTotal { get; set; }
        public decimal PymTotalPaid { get; set; }
        public byte? PymTypeBaler { get; set; } //Empacadora
        public string PymTypeBalerName { get; set; }
        public byte PymState { get; set; }
        public string PymNotes { get; set; }
        public int? OrdID { get; set; }
        public int? OddID { get; set; }
        public int? CrateQuantity { get; set; }
        public int? ActualCrates { get; set; }
        public string OrdDocumentNumber { get; set; }
        public string PymFilename { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
