using System;

namespace SunExpert.Management.Domain
{
    public class MngArchivist
    {
        public int MrcID { get; set; }
        public string MrcAdjunto1 { get; set; }
        public string MrcAdjunto2 { get; set; }
        public string MrcAdjunto3 { get; set; }
        public string MrcAdjunto4 { get; set; }
        public byte? typeDocumentsSap { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}
