using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnBiometricEquipmentCE
    {
        public int? BieID { get; set; }
        public string BieEquipment { get; set; }
        public string BieIP { get; set; }
        public int? BieCom { get; set; }
        public string BiePortIP { get; set; }
        public int? BieTpTransmissionFH { get; set; }
        public byte? BieModel { get; set; }
        public string BieSerie { get; set; }
        public string BieTxtDisplay { get; set; }
        public DateTime? BieRegistrationDate { get; set; }
        public byte? TypeComunication { get; set; }
        public string TypeComunicationName { get; set; }
        public byte? BieStatus { get; set; }
        public string BieStatusName { get; set; }

        public byte? SecStatus { get; set; }
        public string BieModelName { get; set; }

        public int? UsrConnect { get; set; }
    }
}
