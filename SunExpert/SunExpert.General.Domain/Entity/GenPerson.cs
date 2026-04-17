using System;
using System.Collections.Generic;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Domain
{
    public class GenPerson
    {
        public int PrsID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public byte SecStatus { get; set; }
        public byte TypePersonDocument { get; set; }
        public int TypePerson { get; set; }
        public int NatID { get; set; }

        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual List<GenPersonEmail> Emails { get; set; }
        public virtual List<GenPersonTelephone> Telephones { get; set; }
        public virtual List<GenPersonAddress> Addresses { get; set; } = new List<GenPersonAddress>();
    }
}
