namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfAssignCaliberPerson
    {
        public int AcpID { get; set; }
        public int AgdID { get; set; }
        public int PrsID { get; set; }
        public byte TypeCaliber { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public int VrtID { get; set; }

        public byte? TypeCultive { get; set; }
    }
}
