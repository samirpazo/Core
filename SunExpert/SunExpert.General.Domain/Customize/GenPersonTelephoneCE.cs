using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenPersonTelephoneCE
    {
        public int PpnID { get; set; }
        public int PrsID { get; set; }
        public byte? TypePhone { get; set; }
        public string PpnNumberPhone { get; set; }
        public string PpnNumberPhone2 { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? PpnIsDefault { get; set; }
        public string TypePhoneName { get; set; }
        public virtual GenPerson GenPerson { get; set; }
    }
}
