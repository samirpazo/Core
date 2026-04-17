using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasReceptionTransfer
    {
        public int TrtID { get; set; }
        public int HvsID { get; set; } //Numero Programacion de Cosecha
        public string VehPlate { get; set; }
        public int? TrtDriverID { get; set; }
        public string UploadFile { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int FrmID { get; set; }
        public int TransferQuantity { get; set; }
        public DateTime TransferDate { get; set; }

    }
}
