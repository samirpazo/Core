namespace Sunexpert.FreshProduction.Domain
{
    public class PrfReceptionFreshGangCE
    {
        public int RcfGngID { get; set; } //ID PRIMARIO
        public byte? SampleBrix { get; set; } //VERIFICAR SI HA SIDO MUESTRADO POR BRIX
        public byte? SampleDamage { get; set; } //VERIFICAR SI HA SIDO MUESTRADO POR Damage
        public int? RcsGngID { get; set; } //Id de Cuadrilla
        public int? GngNumberGang { get; set; } //Numero de Cuadrilla
        public int? RcfID { get; set; } //Id de Programacion de Cosecha
        public string RcfCode { get; set; } //Id de Programacion de Cosecha
        public byte? TypeAlert { get; set; } //tipo de alerta
        public int? FrmID { get; set; } //Id de Capataz
        public string RcfNumberReferralGuide { get; set; }
        public string FrmName { get; set; } //Nombre de Capataz
        public int? FrmQuantityHarvester { get; set; } //Cantidad de Cosechadores
        public int? FrmQuantityEstimate { get; set; } //Cantidad de Jabas, Bines Programados
        public int? FrmQuantityReal { get; set; } //Cantidad Real
        public byte? TypeProcessingPlant { get; set; } //Tipo de planta procesadora

        public int? FltID { get; set; } //Id de Lote
        public string FltName { get; set; } //Nombre de Lote



        public int? UsrCreateID { get; set; }
        public byte? SecStatus { get; set; }




        //Para Pesado por Lote
        public int? PrdID { get; set; } //Id de Productor
        public string PrdCardName { get; set; } //Nombre de Productor
        public string FagName { get; set; }

        public string VrtName { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string TcDescription { get; set; }



        //Datos de Vehiculo
        public int? NtpIDDriver { get; set; }
        public string DriverName { get; set; }
        public string VehPlate { get; set; }


        //
        public string TypeChargeName { get; set; }
        public byte? TypeCultive { get; set; }

        public string SquObservationBrix { get; set; }
    }
}
