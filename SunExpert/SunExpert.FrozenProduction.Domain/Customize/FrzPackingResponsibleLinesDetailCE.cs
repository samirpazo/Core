using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingResponsibleLinesDetailCE
    {


        public int? PrlID { get; set; }
        public int? PlpID { get; set; }
        public string PrlName { get; set; }
        public string PrlLastName { get; set; }
        public string PrlDocumentNumer { get; set; }
        public int? NtpID { get; set; }
        public int? PrsID { get; set; }
        public byte? PrlState { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string PrlFullName { get; set; }
    }
}
