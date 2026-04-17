namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicProjectCE
    {
        public int PrjID { get; set; }
        public string PrjName { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        //filtros
        public byte IsAdmin { get; set; }
        public int UsrID { get; set; }
    }
}
