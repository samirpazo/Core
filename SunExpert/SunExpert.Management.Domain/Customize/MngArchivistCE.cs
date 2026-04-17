using System;

namespace SunExpert.Management.Domain.Customize
{
    public class MngArchivistCE
    {
        public int? MrcID { get; set; }
        public int? PkpID { get; set; }
        public string MrcAdjunto1 { get; set; }
        public string MrcAdjunto2 { get; set; }
        public string MrcAdjunto3 { get; set; }
        public string MrcAdjunto4 { get; set; }
        public byte? typeDocumentsSap { get; set; }
        // public byte? SecStatus { get; set; }
        public int? McdID { get; set; }
        public string McdNumDocument { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public string DedDescription { get; set; }
        public byte? SapStatus { get; set; }
    }
}
