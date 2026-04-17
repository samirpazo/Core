namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzLotProdCalibratedSupplyCE
    {
        public int LcsID { get; set; }
        public int? RcfID { get; set; } // FK
        public int? PrdID { get; set; } //Id de Productor
        public string PrdCardName { get; set; } //Nombre de Productor
        public int? FagID { get; set; } //Id de Fundo
        public string FagName { get; set; } //Nombre de Fundo
        public string FagAddres { get; set; } //Direccion de Fundo
        public int? FltID { get; set; } //Id de Lote
        public string FltName { get; set; } //Nombre de Lote
        public int? VrtID { get; set; } //ID De Variedad
        public string VrtName { get; set; }
        public byte? TypeCrop { get; set; } //Tipo de Cultivo -- Organico - Convencional
        public string TypeCropName { get; set; }
        public byte? TypeCultive { get; set; } //Tipo de Cultivo -- Mango, Palto
        public string TypeCultiveName { get; set; }
        public byte? TypeOrigin { get; set; } //Tipo de Procedencia
        public string TypeOriginName { get; set; } //Nombre Procedencia
        public byte? TypeService { get; set; } //Tipo de Servicio
        public string TypeServiceName { get; set; }
        public byte? RcfState { get; set; }
        public byte? SecStatus { get; set; }
        public int? AmountJabasWeigh { get; set; }
        public int? LcsAmountSupply { get; set; }
        public int? LcsAmountSupplyReal { get; set; }
        public byte? TypeCalibrator { get; set; }
        public byte? TypeReception { get; set; }
        public byte? TypeTub { get; set; }
        public int? WpbID { get; set; }
        public int? LdhQuantityJaba { get; set; } //Jabas calibradas

        public int? IsDisinfected { get; set; }
    }
}
