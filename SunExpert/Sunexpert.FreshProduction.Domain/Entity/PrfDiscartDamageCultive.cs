namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfDiscartDamageCultive
    {

        public int DdcID { get; set; }
        public byte TypeCultive { get; set; }
        public string DdcDescription { get; set; }
        public string DdcAbbreviation { get; set; }
        public byte TypeDamage { get; set; }
        public byte DdcStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        //public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        //public DateTime SecUpdate { get; set; }

    }
}
