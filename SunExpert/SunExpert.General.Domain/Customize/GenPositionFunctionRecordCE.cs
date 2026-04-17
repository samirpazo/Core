using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenPositionFunctionRecordCE
    {
        public int PsrID { get; set; }
        public int? PfnID { get; set; }
        public int? PstID { get; set; }
        public string PfnDescription { get; set; }
        public Nullable<byte> PfnIsPrimary { get; set; }
        public byte? SecStatus { get; set; }
        public byte? PfnStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string UsrName { get; set; }
        public string Comment { get; set; }
        public int? Line { get; set; }
    }
}
