using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnMedicRest
    {
        public int MdrID { get; set; }
        public int WacID { get; set; }
        public string MdrDiagnosis { get; set; }
        public byte TypeMedicalCertificate { get; set; }
        public string MdrCertificateNumber { get; set; }
        public string MdrObservation { get; set; }
        public string MdrTreatingDoctor { get; set; }
        public string MdrCodDoctor { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual HmnWorkerAllowance HmnWorker { get; set; }


    }
}
