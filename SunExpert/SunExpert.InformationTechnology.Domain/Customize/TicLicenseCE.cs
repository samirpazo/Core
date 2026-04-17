using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicLicenseCE
    {
        public int LcsID { get; set; }
        public byte? TypeLicense { get; set; }
        public string TypeLicenseName { get; set; }
        public byte? TypeLicensePlan { get; set; }
        public string TypeLicensePlanName { get; set; }
        public byte? LcsStandar { get; set; }
        public string LcsStandarName { get; set; }
        public int? LcsQuantity { get; set; }
        public DateTime LcsDateBegin { get; set; }
        public DateTime LcsDateEnd { get; set; }
        public string LcsObservation { get; set; }
        public byte? LcsStatus { get; set; }
        public string LcsStatusName { get; set; }
        public string LcsStatusColor { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
