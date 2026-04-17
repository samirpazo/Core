namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasReceptionSurveillanceGang
    {
        public int RcsGngID { get; set; }
        public int GngID { get; set; } //Id de Cuadrilla
        public int HvsID { get; set; } //Id de Programacion de Cosecha
        public int RcsID { get; set; } //Id de Recepcion Surveillance
        public int FrmID { get; set; } //Id de Capataz
        public int SpvID { get; set; } //Id de Supervisor
        public int FrmQuantityHarvester { get; set; } //Cantidad de Cosechadores
        public int FrmQuantityEstimate { get; set; } //Cantidad de Jabas, Bines Programados
        public int FrmQuantityReal { get; set; } //Cantidad Real
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        //public int PrdID { get; set; } //Id de Productor
        public int FltID { get; set; } //Id de Lote


        //Datos de Vehiculo
        public int NtpIDDriver { get; set; }
        public string DriverName { get; set; }
        public string VehPlate { get; set; }
        public string TasGngNumberGuideRemitente { get; set; }
        public string TasGngNumberGuideMaterials { get; set; }
        public string VehPlateSecondary { get; set; }
        public virtual TasReceptionSurveillance TasReceptionSurveillance { get; set; }
    }
}
