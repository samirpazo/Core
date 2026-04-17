using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentRentalCE
    {
        public int ErID { get; set; }
        public int CgeId { get; set; }
        public int? CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string ReturnDescription { get; set; }
        public int Status { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
