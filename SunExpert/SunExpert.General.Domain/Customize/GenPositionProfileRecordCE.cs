using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenPositionProfileRecordCE
    {
        public int PpdID { get; set; }
        public int? PprID { get; set; }
        public int? PstID { get; set; }
        public int? TypeProfile { get; set; }
        public string PprDescription { get; set; }
        public Nullable<byte> PprQualificationValue { get; set; }
        public string PprQualificationDescription { get; set; }
        public byte? SecStatus { get; set; }
        public byte? PpdStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual GenPosition GenPosition { get; set; }
        public string UsrName { get; set; }
        public string Comment { get; set; }
        public int? Line { get; set; }
    }
}
