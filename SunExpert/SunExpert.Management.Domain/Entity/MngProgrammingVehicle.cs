using System;

namespace SunExpert.Management.Domain
{
    public partial class MngProgrammingVehicle
    {
        public int PrgID { get; set; }
        public int VehID { get; set; }
        public DateTime PrgDate { get; set; }
        public DateTime? PrgTravelInitDate { get; set; }
        public DateTime? PrgTravelInitHour { get; set; }
        public DateTime? PrgTravelEstimatedDate { get; set; }
        public DateTime? PrgTravelEstimatedHour { get; set; }
        public DateTime? PrgTravelEndDate { get; set; }
        public DateTime? PrgTravelEndHour { get; set; }
        public int CceID { get; set; }
        public int? NtpDriverID { get; set; }
        public string NpdDocumentNumber { get; set; }
        public string PrgObservation { get; set; }
        public decimal? PrgMileageInit { get; set; }
        public decimal? PrgMileageEnd { get; set; }
        public decimal? PrgMileage { get; set; }
        public byte PrgStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}
