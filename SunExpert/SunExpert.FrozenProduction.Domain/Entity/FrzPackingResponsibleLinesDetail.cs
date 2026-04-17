using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingResponsibleLinesDetail
    {
        [Key]
        public int PrlID { get; set; }// verificar 1
        public int PlpID { get; set; } // verificar 2
        public string PrlName { get; set; }
        public string PrlLastName { get; set; }
        public string PrlDocumentNumer { get; set; }
        public int NtpID { get; set; }
        public int PrsID { get; set; }
        public byte PrlState { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public virtual FrzPackingLinesOutProcess FrzPackingLinesOutProcess { get; set; }
    }
}
