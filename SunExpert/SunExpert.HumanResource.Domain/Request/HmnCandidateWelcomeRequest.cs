using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain.Request
{
    public class HmnCandidateWelcomeRequest
    {
        public int CprID { get; set; }
        public DateTime CprStartDate { get; set; }
        public string Observation { get; set; }
    }
    public class HmnPrepareWelcomeEmailResponse
    {
        public int CprID { get; set; }
        public string EmailTo { get; set; }
        public string Subject { get; set; }
        public string FullName { get; set; }
        public string PositionName { get; set; }
        public DateTime? CprStartDate { get; set; }
        public string StartDateText { get; set; }
        public bool CprSendNotification { get; set; }
    }

    public class HmnWelcomeAssetFileResponse
    {
        public string NameFile { get; set; }
        public byte[] AttachmentBytes { get; set; }
        public string FileType { get; set; }
    }

    public class HmnWelcomeAssetsResponse
    {
        public string TemplateHtml { get; set; }
        public List<HmnWelcomeAssetFileResponse> Files { get; set; }
        public string BackgroundImageDataUrl { get; set; }
    }
}
