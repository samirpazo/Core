using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenPersonAddressCE
    {
        public int PadID { get; set; }
        public int PrsID { get; set; }
        public string PadCodeUbigeo { get; set; }
        public string PadAddress { get; set; }
        public string PadAddressReference { get; set; }
        public string PadStreet { get; set; }
        public string PadDepartment { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? ZonID { get; set; }
        public byte? PadIsDefault { get; set; }
        public byte? TypeAddress { get; set; }
        public string TypeAddressName { get; set; }
        public string ZonName { get; set; }
        public virtual GenPerson GenPerson { get; set; }
    }
}
