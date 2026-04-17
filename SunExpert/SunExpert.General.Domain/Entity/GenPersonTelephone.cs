using System;

namespace SunExpert.General.Domain
{
    public class GenPersonTelephone
    {
        public int PpnID { get; set; }
        public int PrsID { get; set; }
        public byte? TypePhone { get; set; }
        public string PpnNumberPhone { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public byte? PpnIsDefault { get; set; }
        public virtual GenPerson GenPerson { get; set; }
    }
}
