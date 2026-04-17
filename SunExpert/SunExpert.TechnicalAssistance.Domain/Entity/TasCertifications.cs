using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasCertifications
    {
        public int CrtID { get; set; }
        //Delete FagID
        //public int FagID { get; set; }
        //Recently added
        public int FltID { get; set; }
        public byte StatusCertification { get; set; }
        public byte TypeCertification { get; set; }
        public byte? TypeCertificationDetail { get; set; }
        //Delete TypeCrop
        //public byte TypeCrop { get; set; }
        //Delete TypeVariety
        //public byte TypeVariety { get; set; }
        public string CrtCode { get; set; }
        public string CrtNumberCertificate { get; set; }
        public DateTime CrtDateEnd { get; set; }
        public DateTime CrtDateBegin { get; set; }
        public string CrtObservation { get; set; }
        public decimal CrtZonaCertified { get; set; }
        public decimal CrtVolumeCertified { get; set; }
        public byte SecStatus { get; set; }
        public byte CrtStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string CrtNameCertificationFile { get; set; }
        public string CrtCertificateHolder { get; set; }
        public byte? CrtProcessCertification { get; set; }
        //public virtual List<TasFarmLot> TasFarmLot { get; set; }
        public int CmaID { get; set; }
    }
}
