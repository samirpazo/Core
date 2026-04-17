using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnMarkingCE
    {
        public int? MrkID { get; set; }
        public DateTime? MrkMarking { get; set; }
        public string MrkIncidence { get; set; }
        public string AreName { get; set; }
        public string MrkStatusMarking { get; set; }
        public string MrkRangeName { get; set; }
        public byte? MrkTypeStatusMarking { get; set; }
        public DateTime? MrkRegistrationDate { get; set; }
        public byte? MrkStatus { get; set; }
        public int? PrsID { get; set; }
        public int? NtpID { get; set; }
        public int? WkrID { get; set; }
        public DateTime? MrkOfficialEntry { get; set; }
        public DateTime? MrkOfficialExit { get; set; }
        public int? MrkOfficialRefreshment { get; set; }
        public int? MrkRange { get; set; }
        public byte? MrkType { get; set; }
        public string MrkObservation { get; set; }
        public int? UsrID { get; set; }
        public byte? MrkDawn { get; set; }
        public byte? MrkShift { get; set; }
        public TimeSpan? MrkEarly { get; set; }
        public TimeSpan? MrkTardiness { get; set; }
        public int? BieID { get; set; }
        public DateTime? MrkDateMarking { get; set; }
        public DateTime? MrkDateEntry { get; set; }
        public DateTime? MrkDateExit { get; set; }
        public int? MrkFkMarkingInput { get; set; }
        public int? MrkFKMarkingOut { get; set; }
        public DateTime? MrkMarkingCalculation { get; set; }
        public decimal? MrkMarkingCalculationTime { get; set; }
        public decimal? MrkMarkingCalculationDateTime { get; set; }
        public byte? MrkStatusRank { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string BieEquipmentName { get; set; }
        public string StatusMarkingName { get; set; }
        public DateTime? MrkDate { get; set; }
        public string MrkTime { get; set; }
        public int? SdwID { get; set; }
        public byte? TypeTurno { get; set; }
        public string MrkTypeName { get; set; }
    }
}
