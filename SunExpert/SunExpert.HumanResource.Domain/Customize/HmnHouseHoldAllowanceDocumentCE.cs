using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnHouseHoldAllowanceDocumentCE
    {
        public int HdcID { get; set; }
        public Nullable<int> HadID { get; set; }
        public string HdcLocation { get; set; }
        public string HdcObservation { get; set; }
        public Nullable<byte> SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
