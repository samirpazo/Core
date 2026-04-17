namespace SunExpert.SAP.ServiceLayer.Models
{
    public class SapLoginResponse
    {
        public string? SessionId { get; set; }
        public string? Version { get; set; }
        public int? SessionTimeout { get; set; }
    }
}
