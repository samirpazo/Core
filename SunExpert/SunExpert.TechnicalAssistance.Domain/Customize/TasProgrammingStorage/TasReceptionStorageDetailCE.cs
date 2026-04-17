namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasReceptionStorageDetailCE
    {

        public int RsdID { get; set; }
        public int? RseID { get; set; }
        public int? PsdID { get; set; }

        public int? FltID { get; set; }
        public string FltName { get; set; }
        public byte? TypeLocation { get; set; }
        public string TypeLocationName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public int? PsdQuantity { get; set; }
        public int? PsdQuantityReal { get; set; }
        public int? RsdQuantityReceived { get; set; }
        public byte? SecStatus { get; set; }
        public byte? PsdState { get; set; }
        public int? UsrCreateID { get; set; }

        public byte? TypeCharge { get; set; }
        public string TypeChargeName { get; set; }

    }
}
