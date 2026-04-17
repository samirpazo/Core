using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProgrammingStorageMaquila
    {
        public int PseID { get; set; }
        public int PrdID { get; set; }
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
        public byte TypeLoad { get; set; }
        public virtual List<TasProgrammingStorageMaquilaDetail> TasProgrammingStorageMaquilaDetail { get; set; }
        public byte? TypeEntryMerchandise { get; set; }
        public string NumDocDriver { get; set; }
        public string LicenseDriver { get; set; }
        public byte TypeOrigin { get; set; }
        public byte PseState { get; set; }
        public int FltID { get; set; }
    }
}
