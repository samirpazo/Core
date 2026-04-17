using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnAdmonitionDocumentCE
    {
        public int AdcID { get; set; }
        public int AdmID { get; set; }
        public string AdcFileName { get; set; }
        public System.DateTime AdcDate { get; set; }
        public string AdcObservation { get; set; }
        public Nullable<byte> SecStatus { get; set; }

    }
}
