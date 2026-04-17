namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasCrewsAssistanceHarvester
    {
        public int PrsID { get; set; }
        public int NtpID { get; set; }
        public string cHarvesterDni { get; set; }
        public string cHarvesterName { get; set; }
        public int cGangID { get; set; }
        public byte cExternal { get; set; }
        public int HvsID { get; set; }
        public int FagID { get; set; }
        public int FltID { get; set; }

        public int SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
