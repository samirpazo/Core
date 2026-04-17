using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class ReconsiderationHistory
    {
        public int ReconsiderationID { get; set; }
        public long CacheDetailID { get; set; }
        public DateTime MrkMarkingDate { get; set; }
        public DateTime MrkNewEntryTime { get; set; }
        public DateTime MrkNewExitTime { get; set; }
        public DateTime MrkPrevEntryTime { get; set; }
        public DateTime MrkPrevExitTime { get; set; }
        public string MrkObservation { get; set; }
        public int MrkRequestedBy { get; set; }
        public DateTime MrkRequestedAt { get; set; }
        public byte MrkStatus { get; set; }
        public string AttachmentPath { get; set; }
        public byte SecStatus { get; set; }

    }
}
