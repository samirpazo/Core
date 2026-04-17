using System;

namespace SunExpert.Management.Domain.Customize
{
    public class MngAuthorizedExitEquipmentCE
    {
        public int? AtqID { get; set; }
        public int? NtpID { get; set; }
        public int? PstID { get; set; }
        public byte? TypeEquipment { get; set; }
        public byte? TypeBrand { get; set; }
        public byte? TypeModel { get; set; }
        public string NumSeries { get; set; }
        public DateTime? MngBeginDate { get; set; }
        public DateTime? MngEndDate { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string PstName { get; set; }
        public string NameTypeEquipment { get; set; }
        public string NameTypeBrand { get; set; }
        public string NameTypeModel { get; set; }
        public string Observacion { get; set; }
        public string Monday { get; set; }
        public string Tuesday { get; set; }
        public string Wednesday { get; set; }
        public string Thursday { get; set; }
        public string Friday { get; set; }
        public string Saturday { get; set; }
        public string Sunday { get; set; }
        public int? permanent { get; set; }
        public string MngBeginDatePER { get; set; }
        public string MngEndDatePER { get; set; }
    }
}
