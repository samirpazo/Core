using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.TechnicalAssistance.Domain
{
    //
    public class TasArticleTypeVisita
    {
        [Key]
        public int? AtvID { get; set; }
        public int? ArtID { get; set; }
        public int? DedValue { get; set; }
        public byte? SecStatus { get; set; }
        public byte? AtvStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}