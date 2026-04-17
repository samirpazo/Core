namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzLinesPackingViews
    {
        public int PloID { get; set; }
        public string PloDescription { get; set; }
        public byte PloStatus { get; set; }




        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
