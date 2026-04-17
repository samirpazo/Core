using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnAdmonitionDocument
    {
        public int AdcID { get; set; }
        public int AdmID { get; set; }
        public string AdcFileName { get; set; }
        public System.DateTime AdcDate { get; set; }
        public string AdcObservation { get; set; }
        public Nullable<byte> SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public virtual HmnAdmonition HmnAdmonition { get; set; }
    }
}
