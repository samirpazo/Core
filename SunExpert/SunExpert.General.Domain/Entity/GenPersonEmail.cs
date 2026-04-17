using System;

namespace SunExpert.General.Domain.Entity
{
    public class GenPersonEmail
    {
        public int PemID { get; set; }
        public int PrsID { get; set; }
        public string PemEmail { get; set; }
        public byte? TypeDomainEmail { get; set; }
        public byte? PemIsDefault { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public virtual GenPerson GenPerson { get; set; }
    }
}
