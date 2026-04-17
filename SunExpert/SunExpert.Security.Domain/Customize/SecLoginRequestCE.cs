namespace SunExpert.Security.Domain
{
    public class SecLoginRequestCE
    {
        public string UsrName { get; set; }
        public string UsrPassword { get; set; }
        public int TypeLogin { get; set; } = 1; // Por defecto login normal
    }
}
