namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfTurn
    {

        public int TrnID { get; set; }
        public byte TypeShip { get; set; }
        public byte TypeTurn { get; set; }
        public byte TypeAre { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public byte xFlag { get; set; }


        //public int TrnID { get; set; }
        //public DateTime? TnrDateBegin { get; set; }
        //public DateTime? TrnDateEnd { get; set; }
        public string TnrObservation { get; set; }
        //public string TrnDescription { get; set; }
        //public byte? TypeArea { get; set; }
        ///*public DateTime TnrDateBegin { get; set; }
        //public DateTime TrnDateEnd { get; set; }
        //public string TnrObservation { get; set; }*/
        //public byte? SecStatus { get; set; }
        //public byte? TrnStatus { get; set; }
        ////public byte SecStatus { get; set; }
        //public int? UsrCreateID { get; set; }
        //public DateTime? SecCreate { get; set; }
        //public int? UsrUpdateID { get; set; }
        //public DateTime? SecUpdate { get; set; }
        ////public byte TypeArea { get; set; }
    }
}
