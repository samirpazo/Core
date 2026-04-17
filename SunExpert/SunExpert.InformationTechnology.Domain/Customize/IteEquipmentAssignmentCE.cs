using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class IteEquipmentAssignmentCE
    {
        public int TeaID { get; set; }
        public string TeaName { get; set; }
        public string TeaBrand { get; set; }
        public string TeaSerie { get; set; }
        public string TeaDocumentNumber { get; set; }
        public int? WrkID { get; set; }
        public DateTime? TeaDateInitial { get; set; }
        public DateTime? TeaDateEnd { get; set; }
        public byte? TeaStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string Color { get; set; }
        public string AuthorizationName { get; set; }
        public string WorkerName { get; set; }
        public string TeaModel { get; set; }
        public string TeaType { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }

        public byte? QrStatus { get; set; }
    }
}
