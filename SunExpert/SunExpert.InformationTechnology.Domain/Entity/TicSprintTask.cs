namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicSprintTask
    {
        public int? TstID { get; set; }
        public int? TspID { get; set; }
        public int TskID { get; set; }
        public byte TstOrder { get; set; }
        public byte TstStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
