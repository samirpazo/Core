using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfReasonableExpectationsCE
    {
        public int RexID { get; set; }
        public string RexDescription { get; set; }
        public byte? TypeProductivityMeasurement { get; set; }
        public string TypeProductivityMeasurementText { get; set; }
        public decimal? RexMeasurement { get; set; }
        public byte? TypeUnitOfMeasurement { get; set; }
        public string TypeUnitOfMeasurementText { get; set; }
        public byte RexStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}
