using System;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicSprint
    {
        public int TspID { get; set; }
        public string TspName { get; set; }
        public DateTime? TspStartDate { get; set; }
        public DateTime? TspEndDate { get; set; }
        public DateTime? TspRealStart{ get; set; }
        public DateTime? TspRealEnd { get; set; }
        public byte? TspStatus { get; set; }
        public decimal? TspStoryPoints { get; set; }
        public byte? SecStatus { get; set; } = 1;
        public int UsrCreateID { get; set; }
    }
}
