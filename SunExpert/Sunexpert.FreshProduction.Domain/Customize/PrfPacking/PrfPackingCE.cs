using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingCE
    {
        public int PltID { get; set; } //ID PK
        public int? PltNumberCorrelative { get; set; }
        public int? UwoOrderProductionID { get; set; } //Numero orden de Produccion
        public string UwoLinePackingID { get; set; } //Linea de Empaque ID
        public string UwoCustomerID { get; set; } //ID De Cliente
        public string UwoCustomerName { get; set; } //Nombre de Cliente
        public string UwoMaterialListID { get; set; } //Id de Material
        public decimal? NumInSale { get; set; }
        public string UwoMaterialListName { get; set; }
        public int? UwoMaterialListNumberBoxes { get; set; } //Cantidad de Cajas
        public string UfdProductionCenter { get; set; } //Centro de Produccion
        public int? OrdID { get; set; } //Numero de Pedido


        public decimal? PltWeightNet { get; set; } //Peso Neto
        public decimal? PltGrossWeight { get; set; } //Peso Bruto
        public decimal? PltDestareWeight { get; set; } //Destare Jaba
        public DateTime? PltDate { get; set; } //Fecha de registro
        public byte? PltState { get; set; } //Estado


        public bool? TypeBalance { get; set; } //Saldos 0=No, 1=SI
        public byte? TypeOrigin { get; set; } //Procedencia
        public byte? TypeQualityPallet { get; set; } //Calidad de Pallet
        public string TypeQualityPalletName { get; set; }
        public byte? TypeTurn { get; set; } //Turnos
        public string TypeDestinyPacking { get; set; } //Destino USA, EUR
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; } //Cultivo Mango - Palto
        public string TypeCropName { get; set; } //Tipo Cultivo, Organico, Convencional
        public byte? TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public byte? TypeLine { get; set; }
        public byte? TypeBsnLine { get; set; } // Linea de Negocio
        public string TypeLineName { get; set; } //Linea de Empaque

        public byte? TypeStatusCoolingChamber { get; set; }

        public string TypeZonLocationName { get; set; }

        public int? FagID { get; set; } //Id de Fundo
        public string FagName { get; set; } //Nombre de Fundo
        public int? RcfID { get; set; } //Id de Lote Representativo

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }


        public int? PltFruitxBoxe { get; set; } //Fruta por Caja
        public int? VrtID { get; set; } //Id de Variedad
        public string VrtName { get; set; } //Nombre Variedad
        public int? PlbID { get; set; } //Id de Tabla Saldos
        public byte? TypePresentationPacking { get; set; }


        public byte? inCamera { get; set; }
        public int? inShipment { get; set; }


        public string CameraName { get; set; }
        public DateTime? SecCreate { get; set; }
        public byte? TypeStateShipment { get; set; }


    }
}
