using System;

namespace SunExpert.General.Domain.Entity
{
    public class GenPositionIndicator
    {
        public int IndID { get; set; }
        public int PstID { get; set; }
        public string IndDescription { get; set; }
        public string IndGoal { get; set; }
        public byte IndOrientation { get; set; }
        public byte? IndPeriodicity { get; set; }
        public byte IndUnitMeasurement { get; set; }
        public byte? IndStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte SecStatus { get; set; } = 1;
    }
}
