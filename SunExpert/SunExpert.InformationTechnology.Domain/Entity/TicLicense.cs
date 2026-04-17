using System;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicLicense
    {
        public int LcsID { get; set; }
        public byte? TypeLicense { get; set; }
        public byte? TypeLicensePlan { get; set; }
        public byte? LcsStandar { get; set; }
        public int? LcsQuantity { get; set; }
        public DateTime LcsDateBegin { get; set; }
        public DateTime LcsDateEnd { get; set; }
        public string LcsObservation { get; set; }
        public byte? LcsStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
