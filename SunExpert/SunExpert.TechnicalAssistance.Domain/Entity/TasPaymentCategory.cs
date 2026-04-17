using System;
using System.ComponentModel.DataAnnotations;
namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasPaymentCategory
    {
        [Key]
        public int? CtgID { get; set; }
        public string CtgDescription { get; set; }
        public byte TypePaymentCategory { get; set; }
        public byte TypeDiscardCategory { get; set; }
        public byte TypeCultive { get; set; }
        public byte? TypeShip { get; set; }
        public byte? CtgStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte? TypeLineBusiness { get; set; }
    }
}