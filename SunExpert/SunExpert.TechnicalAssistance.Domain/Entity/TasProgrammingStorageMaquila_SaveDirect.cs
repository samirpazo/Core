using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProgrammingStorageMaquila_SaveDirect
    {
        public int RcfID { get; set; }
        public byte TypeService { get; set; }
        public byte TypeDestiny { get; set; }
        public byte TypeOrigin { get; set; }
        public byte TypeCultive { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeProcessingPlant { get; set; }
        public byte TypeBaler { get; set; }
        public int PrdID { get; set; }
        public int VrtID { get; set; }
        public int TypeEntryMerchandise { get; set; }
        public string TptEnrollment { get; set; }
        public string TptDriverName { get; set; }
        public string NumDocDriver { get; set; }
        public int FltID { get; set; }
        public DateTime? RcfDateReception { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
