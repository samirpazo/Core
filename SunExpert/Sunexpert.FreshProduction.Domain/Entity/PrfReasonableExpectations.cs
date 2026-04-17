using System;
using System.ComponentModel.DataAnnotations;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfReasonableExpectations
    {
        [Key]
        public int RexID { get; set; }
        public string RexDescription { get; set; }
        public byte TypeProductivityMeasurement { get; set; }
        public decimal RexMeasurement { get; set; }
        public byte TypeUnitOfMeasurement { get; set; }
        public byte RexStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
