using System.ComponentModel.DataAnnotations;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfLotProductionDetail
    {
        [Key]
        public int LpdID { get; set; }
        public int LprID { get; set; }
        public int? MarID { get; set; }
        public int? LpdStatus { get; set; }
        public int SecStatus { get; set; }
        public int? PrdID { get; set; }
        public int? FagID { get; set; }
        public int? FltID { get; set; }
        public int? VrtID { get; set; }
        public byte? TypeCrop { get; set; }
        public string LpdNumberReferralGuide { get; set; }
        public virtual PrfLotProduction LotProduction { get; set; }
    }
}
