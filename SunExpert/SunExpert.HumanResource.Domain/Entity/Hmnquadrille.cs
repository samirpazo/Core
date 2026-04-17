using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class Hmnquadrille
    {
        public int GngID { get; set; }
        public string GngName { get; set; }
        public string SreID { get; set; }
        public int? SecStatus { get; set; }
        public DateTime? GngDate { get; set; }
    }
}
