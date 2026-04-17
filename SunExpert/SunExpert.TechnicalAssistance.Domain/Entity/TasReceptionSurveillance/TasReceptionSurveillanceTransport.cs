namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasReceptionSurveillanceTransport
    {
        public int RcsTptID { get; set; }
        public int TptId { get; set; } //Id Primario
        public int HvsID { get; set; } //Numero Programacion de Cosecha
        public int RcsID { get; set; } //Id de Recepcion Surveillance
        public string TptEnrollment { get; set; } //Numero de Placa
        public string TptVehicle { get; set; } //Typo de Vehiculo
        public string TptDriver { get; set; } //Nombre de Chofer
        public int TptTon { get; set; } //Capacidad
        public byte TypeLoad { get; set; } //Tipo de Carga

        //public int? TptFrmID { get; set; }
        //public string TptNumberReferralGuide { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }



        public virtual TasReceptionSurveillance TasReceptionSurveillance { get; set; }
    }
}
