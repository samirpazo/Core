namespace SunExpert.General.Domain
{
    public class GenPushNotificationsCollaborator
    {
        public int PnotID { get; set; }
        public int ColID { get; set; }
        public string ColDNI { get; set; }
        public string ExpoPushToken { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
