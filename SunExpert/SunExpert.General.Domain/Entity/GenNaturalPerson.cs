using System;
using System.Collections.Generic;

namespace SunExpert.General.Domain
{
    public class GenNaturalPerson
    {
        public int NtpID { get; set; }
        public int PrsID { get; set; }
        public string NtpName { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public DateTime NtpBirthDate { get; set; }
        public byte TypeSex { get; set; }
        public byte? NtpDisability { get; set; }
        public string NtpAttach { get; set; }
        //public string NtpNumCard { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public virtual GenPerson GenPerson { get; set; }
        public virtual ICollection<GenNaturalPersonDriver> GenNaturalPersonDriver { get; set; }
        public byte NtpSyndical { get; set; }
    }
}

