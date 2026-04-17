using System;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class IteEquipmentAssignment
    {
        public int TeaID { get; set; }
        public string TeaName { get; set; }
        public string TeaBrand { get; set; }
        public string TeaSerie { get; set; }
        public string TeaDocumentNumber { get; set; }
        public DateTime TeaDateInitial { get; set; }
        public DateTime? TeaDateEnd { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public string TeaType { get; set; }
        public string TeaModel { get; set; }

        //public byte? QrStatus { get; set; }
    }
}
