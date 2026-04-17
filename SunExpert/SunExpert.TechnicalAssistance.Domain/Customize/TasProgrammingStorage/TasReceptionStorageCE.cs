using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasReceptionStorageCE
    {

        public int RseID { get; set; }
        public int PseID { get; set; }
        public int? PrdID { get; set; }
        public string PrdName { get; set; }
        public int? FltID { get; set; }
        public string FltName { get; set; }
        public DateTime PseAproximateArrivaleDate { get; set; }
        public string TptEnrollment { get; set; }
        public string TptDriverName { get; set; }

        public byte TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public byte? TypeTransport { get; set; }
        public string TypeTransportName { get; set; }
        public byte? PseState { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        public int? RseQuantityReceived { get; set; }
        public string RseNumberGuide { get; set; }
        public string RseNumberGuideCarrier { get; set; }
        public DateTime? RseDateReception { get; set; }

        public int? Line { get; set; }
        public string TypeBalerName { get; set; }
        public string TypeChargeName { get; set; }
        public int PseQuantity { get; set; }
        public string LgsNumberGuide { get; set; }


        //public byte TypeLocation { get; set; }
        //public string TypeLocationName { get; set; }
        //public byte TypeCultive { get; set; }
        //public string TypeCultiveName { get; set; }
        //public byte TypeCrop { get; set; }
        //public string TypeCropName { get; set; }
        //public int VrtID { get; set; }
        //public string VrtName { get; set; }
        //public byte TypeDestiny { get; set; }
        //public string TypeDestinyName { get; set; }
        //public int PsdQuantity { get; set; }
        //public byte SecStatus { get; set; }
        //public string PsdStateName { get; set; }
        //public byte PsdState { get; set; }


        ////Datos de Recepcion
        //public int PseID { get; set; }
        //public int? RseQuantityReceived { get; set; }
        //public string RseNumberGuide { get; set; }
        //public string RseNumberGuideCarrier { get; set; }
        //public DateTime? RseDateReception { get; set; }





    }
}
