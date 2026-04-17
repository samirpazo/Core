namespace Sunexpert.FreshProduction.Domain
{
    public class PrfReceptionFreshTransport
    {
        public int RcfTptID { get; set; } //Id principal de Tabla Actual
        public int RcsTptID { get; set; } //Id Primario de Tabla anterior
        public int RcsID { get; set; }//Id de Recepcion Surveillance
        public int RcfID { get; set; }  //Id de Recepcion de Frescos
        public string TptEnrollment { get; set; } //Numero de Placa
        public string TptVehicle { get; set; } //Typo de Vehiculo
        public string TptDriver { get; set; } //Nombre de Chofer
        public int TptTon { get; set; } //Capacidad
        public byte TypeLoad { get; set; } //Tipo de Carga
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public virtual PrfReceptionFresh PrfReceptionFresh { get; set; }
    }
}
