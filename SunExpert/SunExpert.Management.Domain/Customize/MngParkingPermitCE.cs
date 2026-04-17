using System;
using System.Collections.Generic;

namespace SunExpert.Management.Domain.Customize
{
    public class MngParkingPermitCE
    {
        public int PkpID { get; set; }
        public int? PrsID { get; set; }
        public int? WrkID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public byte? PkpStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpName { get; set; }
        public string DateBeginString { get; set; }
        public string DateEndString { get; set; }
        public string Messagge { get; set; }
        public string MessaggeAccess { get; set; }
        public string color { get; set; }
        public int? Register { get; set; }
        public int? TypeImcome { get; set; }
        public string LicensePlate { get; set; }
        public byte? PropertyCard { get; set; }
        public byte? Soat { get; set; }
        public byte? license { get; set; }
        public virtual List<MngParkingPermitVehiclesCE> ListVehicle { get; set; }
    }
}
