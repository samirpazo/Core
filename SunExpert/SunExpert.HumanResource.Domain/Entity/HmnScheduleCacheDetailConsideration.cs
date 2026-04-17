using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnScheduleCacheDetailConsideration
    {
        public long CacheDetailID { get; set; }
        public int RequestedBy { get; set; }
        public DateTime MarkingDate { get; set; }
        public DateTime NewEntryTime { get; set; }
        public DateTime NewExitTime { get; set; }
        public DateTime PrevEntryTime { get; set; }
        public DateTime PrevExitTime { get; set; }
        public string Observation { get; set; }
        public string AttachmentPath { get; set; }

    }
}
