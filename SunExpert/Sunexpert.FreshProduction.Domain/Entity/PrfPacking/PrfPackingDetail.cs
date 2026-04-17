namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingDetail
    {
        public int PldID { get; set; } //PK
        public int PltID { get; set; } //Id de Pallet FK
        public int? RcfID { get; set; } //ID De lote de Produccion
        public int? FagID { get; set; } //Id de Fundo
        public int? PldQuantityBoxes { get; set; } //Cantidad de Cajas
        public byte? TypeCaliber { get; set; } //Calibre
        public int? VrtID { get; set; } //Variedad
        public int? PldFruitxBoxe { get; set; }  //Fruta x Caja
                                                 // public int? PldNumberProcess { get; set; } //Numero de Procesos
        public int? LlpID { get; set; }
        public int? LppID { get; set; }
        public decimal? PldNumInSale { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }


        //Eviados desde reempaque
        public int? PlbID { get; set; } //Id de Tabla Saldos
        public int PldIDOLD { get; set; } // ID de tabla detail antiguo

        public byte TypeDestiny { get; set; }

        public virtual PrfPacking PrfPacking { get; set; }
    }
}
