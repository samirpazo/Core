namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasReceptionSurveillanceGangCE
    {
        public int RcsGngID { get; set; } //ID PRIMARIO
        public int? GngID { get; set; } //Id de Cuadrilla
        public int? GngNumberGang { get; set; } //Numero de Cuadrilla
        public int? HvsID { get; set; } //Id de Programacion de Cosecha
        public int? FrmID { get; set; } //Id de Capataz
        public string FrmName { get; set; } //Nombre de Capataz
        public int? FrmQuantityHarvester { get; set; } //Cantidad de Cosechadores
        public int? FrmQuantityEstimate { get; set; } //Cantidad de Jabas, Bines Programados
        public int? FrmQuantityReal { get; set; } //Cantidad Real


        //public int PrdID { get; set; } //Id de Productor
        //public string PrdCardName { get; set; } //Nombre de Productor
        public int? FltID { get; set; } //Id de Lote
        public string FltName { get; set; } //Nombre de Lote
        public byte? SecStatus { get; set; }

        //Datos de Vehiculo
        public int? NtpIDDriver { get; set; }
        public string DriverName { get; set; }
        public string VehPlate { get; set; }

        public string VehPlateSecondary { get; set; }

        public string TasGngNumberGuideRemitente { get; set; }
        public string TasGngNumberGuideMaterials { get; set; }
    }
}
