using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingResponsibleLines
    {
        [Key]
        public int? RldID { get; set; }
        public int? PrlID { get; set; }
        public int? PbpID { get; set; }
        public int? PlpID { get; set; }
        public byte? RldState { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
