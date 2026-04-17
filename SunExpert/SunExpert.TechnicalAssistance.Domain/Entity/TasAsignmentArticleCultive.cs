using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.TechnicalAssistance.Domain
{
    class TasAsignmentArticleCultive
    {
        [Key]
        public int CadID { get; set; }
        public int? ArtCode { get; set; }
        public int? DedID { get; set; }
        public byte? CadStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
