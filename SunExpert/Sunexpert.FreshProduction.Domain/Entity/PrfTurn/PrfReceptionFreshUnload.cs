namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfReceptionFreshUnload
    {
        public int RftID { get; set; }
        public int? RcfID { get; set; }

        public byte TypeShip { get; set; }
        public byte? TypeDoll { get; set; }

        public string RftPlate { get; set; } // ESTA EN OBSERVACIÓN SE DESCOMENTO
        public string TptEnrollment { get; set; }
        //public int? RftQuantityBoxes { get; set; }
        public int? AtaID { get; set; }
        //public int? TrnID { get; set; }
        //public int? RftQuantityPeople { get; set; }
        //public DateTime RftDateEnd { get; set; }
        //public DateTime? RftDateBegin { get; set; }
        //public byte? TypeDoorFresh { get; set; }
        public byte? SecStatus { get; set; }
        //public DateTime SecCreate { get; set; }
        //public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        //public int? UsrUpdateID { get; set; }

    }
}
