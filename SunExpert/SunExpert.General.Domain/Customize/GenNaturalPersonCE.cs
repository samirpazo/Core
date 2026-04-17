
using System;
using System.Collections.Generic;

namespace SunExpert.General.Domain
{
    public class GenNaturalPersonCE
    {
        public int NtpID { get; set; }
        public int PrsID { get; set; }
        public string NtpName { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string TextSexText { get; set; }
        public string NtpMaternalSurname { get; set; }
        public DateTime? NtpBirthDate { get; set; }
        public byte? TypeSex { get; set; }
        public byte? NtpDisability { get; set; }
        public string NtpAttach { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? WkrID { get; set; }
        public GenPersonCE GenPerson { get; set; }
        public List<GenNaturalPersonDriverCE> GenNaturalPersonDriver { get; set; }
        public byte NtpSyndical { get; set; }
    }
}
