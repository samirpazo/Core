using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnRecruitmentProcess
    {
        public int RprID { get; set; }
        public int ReqID { get; set; }
        public int RprStatus { get; set; }
        public int? PstResponsibleID { get; set; }
        public int? ParentRprID { get; set; }
        public DateTime? AllowReopenUntil { get; set; }
        public string TemplateJSON { get; set; }
        public int? RprCloseDate { get; set; }
        public int UsrCreateID { get; set; }
    }
}
