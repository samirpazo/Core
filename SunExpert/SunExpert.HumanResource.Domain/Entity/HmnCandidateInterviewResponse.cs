using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnCandidateInterviewResponse
    {
        public int CirID { get; set; }
        public int CprID { get; set; }
        public string ColumnName { get; set; }
        public string Value { get; set; }
        public int? UsrInterviewerID { get; set; }
        public DateTime? InterviewDate { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
    }
}
