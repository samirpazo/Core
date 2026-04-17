namespace SunExpert.General.Domain.Entity
{
    public class GenCompany
    {
        public int CpyID { get; set; }
        public string CpyBusinessName { get; set; }
        public string CpyTradename { get; set; }
        public string CpyRuc { get; set; }
        public string CpyAddress { get; set; }
        public string CpyEmail { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
