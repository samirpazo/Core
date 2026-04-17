namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingDetailCE
    {

        public int PldID { get; set; } // PK
        public int? PltID { get; set; } //Id de Pallet FK
        public int? RcfID { get; set; } //ID De lote de Produccion
        public string RcfCode { get; set; } //samir
        public int? FagID { get; set; } //Id de Fundo
        public int? PldQuantityBoxes { get; set; } //Cantidad de Cajas
        public byte? TypeCaliber { get; set; } //Calibre
        public string TypeCaliberName { get; set; } //Nombre Calibre
        public byte? TypeLine { get; set; }
        public string TypeLineName { get; set; } //Linea de Empaque
        public int? VrtID { get; set; } //Variedad
        public string VrtName { get; set; } //Nombre de Variedad
        public int? PldFruitxBoxe { get; set; } //Fruta x Caja
        //public int? PldNumberProcess { get; set; } //Numero de Procesos
        public int? LlpID { get; set; }
        public int? LppID { get; set; }
        public decimal? PldNumInSale { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public string FagName { get; set; }

        public string TcDescription { get; set; } //certificaciones
        public string TypeCropName { get; set; }
        public string TypeZonLocationName { get; set; }

        public byte TypeCultive { get; set; }

        public int? PltCorrelative { get; set; }
        public int? PckPrePackingNumber { get; set; }
        public int? OrdID { get; set; }
        public string TypePriority { get; set; }
    }
}
