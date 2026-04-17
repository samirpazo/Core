namespace SunExpert.HumanResource.Domain.Request
{
    public class HmnCandidateNotificationRequest
    {
        public int CprID { get; set; }
        public bool CprSendNotification { get; set; }
    }
}
