namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfCountingBoxesPresentation
    {
        public int CbpID { get; set; }
        public int SppID { get; set; }
        public int ShiID { get; set; }
        public string CbpCode { get; set; }
        public string CbpNumberDocument { get; set; }

        public byte? TypeDestiny { get; set; }
        public byte? TypeLine { get; set; }
        public byte? TypeBelt { get; set; }
        public byte? TypeCaliber { get; set; }

        public byte? TypeArea { get; set; }
        public int? PrcID { get; set; }

        public int? TrnID { get; set; }


        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        // public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        //public DateTime SecUpdate { get; set; }
    }
}
