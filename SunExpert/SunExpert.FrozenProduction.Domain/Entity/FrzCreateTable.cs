namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCreateTable
    {
        public int CttID { get; set; }
        public string CttName { get; set; }
        public byte CttCapacity { get; set; }
        public byte CttPosition { get; set; }
        public int CttStatus { get; set; }
        public int LncID { get; set; }

        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

    }
}
