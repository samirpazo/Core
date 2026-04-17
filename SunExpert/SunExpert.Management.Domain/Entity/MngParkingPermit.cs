using System;
using System.Collections.Generic;

namespace SunExpert.Management.Domain.Entity
{
    public partial class MngParkingPermit
    {
        public int PkpID { get; set; }
        public int PrsID { get; set; }
        public int WrkID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public byte PkpStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public byte license { get; set; }
        public virtual List<MngParkingPermitVehicles> ListVehicle { get; set; }
    }
}
