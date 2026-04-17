namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzTypeExitCategory
    {
        public int CecID { get; set; }
        public string CecDescription { get; set; }
        //public int PdcID { get; set; }
        public int TypeFreezing { get; set; }
        public byte CecState { get; set; }
        public string CecColor { get; set; }


        public byte typeCultive { get; set; }


        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
