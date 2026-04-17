using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnPublicRecruitmentContactEvent
    {
        public int EventID { get; set; }
        public int PmaID { get; set; }
        public int MrcID { get; set; }
        public byte Channel { get; set; }
        public string Provider { get; set; }
        public string TemplateName { get; set; }
        public string MessageProviderID { get; set; }
        public byte SendStatus { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime SentAt { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}