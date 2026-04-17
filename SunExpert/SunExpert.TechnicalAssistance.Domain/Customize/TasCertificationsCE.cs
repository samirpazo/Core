using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasCertificationsCE
    {
        public int? CrtID { get; set; }
        //public int FagID { get; set; }
        public int? FltID { get; set; }
        public int? FltName { get; set; }
        public byte? StatusCertification { get; set; }
        public string StatusCertificationText { get; set; }
        public byte? TypeCertification { get; set; }
        public byte? TcID { get; set; }
        public string TypeCertificationText { get; set; }
        public byte? TypeCertificationDetail { get; set; }
        public byte? TcdID { get; set; }
        public string TypeCertificationDetailText { get; set; }
        //public byte TypeCrop { get; set; }
        //public string TypeCropText { get; set; }
        //public byte TypeVariety { get; set; }
        //public string TypeVarietyText { get; set; }
        public string CrtCode { get; set; }
        public string CrtNumberCertificate { get; set; }
        public DateTime? CrtDateEnd { get; set; }
        public DateTime CrtDateBegin { get; set; }
        public string CrtObservation { get; set; }
        public string PrdNumberCertificate { get; set; }
        public string PrdCode { get; set; }
        public decimal? CrtZonaCertified { get; set; }
        public decimal? CrtVolumeCertified { get; set; }
        public byte? SecStatus { get; set; }
        public byte? CrtStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string CrtNameCertificationFile { get; set; }
        public string CrtCertificateHolder { get; set; }
        public byte? CrtProcessCertification { get; set; }
        public int? CmaID { get; set; }
        public string CmaName { get; set; }

    }
}
