namespace Sunexpert.FreshProduction.Domain
{
    public class PrfReceptionFreshGang
    {
        public int RcfGngID { get; set; } //Id Principal de Tala Actual
        public int RcsGngID { get; set; } //Id Primario de Tabla Anterior
        public int RcsID { get; set; } //Id de RECEPCION DE VIGILANCIA
        public int RcfID { get; set; } //Id de Recepcion Frescos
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

        public virtual PrfReceptionFresh PrfReceptionFresh { get; set; }
    }
}
