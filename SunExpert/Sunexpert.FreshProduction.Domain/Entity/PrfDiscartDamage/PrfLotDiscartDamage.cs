namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfLotDiscartDamage
    {

        public int LddID { get; set; }
        public int LdhID { get; set; }
        public int DdcID { get; set; }
        public int RcfID { get; set; }
        public int LddValue { get; set; }
        public byte LddStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public virtual PrfLotDiscartDamageHeader PrfLotDiscartDamageHeader { get; set; }

    }
}
