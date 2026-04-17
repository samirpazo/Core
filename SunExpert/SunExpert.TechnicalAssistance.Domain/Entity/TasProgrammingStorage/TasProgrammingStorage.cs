using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProgrammingStorage
    {

        public int PseID { get; set; }
        public int PrdID { get; set; }
        //public int? FagID { get; set; }
        //public int? FltID { get; set; }
        public byte TypeService { get; set; }
        public byte TypeProcessingPlant { get; set; }
        public byte TypeBaler { get; set; }

        public byte TypeDestiny { get; set; }
        public byte TypeTransport { get; set; }
        public DateTime PseAproximateArrivaleDate { get; set; }
        public string TptEnrollment { get; set; }
        public string TptDriverName { get; set; }
        public byte TypeCharge { get; set; }
        public int UsrCreateID { get; set; }
        public byte SecStatus { get; set; }
        public virtual List<TasProgrammingStorageDetail> TasProgrammingStorageDetail { get; set; }
        public byte? TypeEntryMerchandise { get; set; }
        public string NumDocDriver { get; set; }
        public string LicenseDriver { get; set; }
        public byte? TypeMode { get; set; }
        //public int cProgrammingStorageID { get; set; }
        //public int cTypeTransport { get; set; }
        //public int cBusinessParner { get; set; }
        //public int cDestinyID { get; set; }
        //public DateTime cDateIPick { get; set; }
        //public DateTime cAproximateArrivaleDate { get; set; }
        //public TimeSpan cAproximateArrivaleHour { get; set; }
        //public string cVehPlate { get; set; }
        //public byte SecStatus { get; set; }
    }
}
