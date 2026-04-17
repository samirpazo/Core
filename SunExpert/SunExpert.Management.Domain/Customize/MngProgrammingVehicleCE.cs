using System;

namespace SunExpert.Management.Domain
{
    public partial class MngProgrammingVehicleCE
    {
        public int PrgID { get; set; }
        public int? VehID { get; set; }
        public string VehPlate { get; set; }
        public string TypeVehicleText { get; set; }
        public DateTime? PrgDate { get; set; }
        public DateTime? PrgTravelInitDate { get; set; }
        public DateTime? PrgTravelInitHour { get; set; }
        public DateTime? PrgTravelEstimatedDate { get; set; }
        public DateTime? PrgTravelEstimatedHour { get; set; }
        public DateTime? PrgTravelEndDate { get; set; }
        public DateTime? PrgTravelEndHour { get; set; }
        public int CceID { get; set; }
        public string CceName { get; set; }
        public int? PrsID { get; set; }
        public int? NtpDriverID { get; set; }
        public string NtpDriverName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string NpdDocumentNumber { get; set; }
        public DateTime? NpdDocumentEnd { get; set; }
        public string PrgObservation { get; set; }
        public decimal? PrgMileageInit { get; set; }
        public decimal? PrgMileageEnd { get; set; }
        public decimal? PrgMileage { get; set; }
        public byte? PrgStatus { get; set; }
        public string PrgStatusText { get; set; }
        public byte SecStatus { get; set; }
    }
}
