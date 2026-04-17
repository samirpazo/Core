using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPacking
    {
        public int PltID { get; set; }//ID PK
        public int UwoOrderProductionID { get; set; } //Numero orden de Produccion
        public string UwoLinePackingID { get; set; }  //Linea de Empaque ID
        public string UfdProductionCenter { get; set; } //Centro de Produccion
        public int UfdProductionCenterID { get; set; } //Centro Produccion ID
        public string UwoMaterialListID { get; set; } //Id de Material
        public int UwoMaterialListNumberBoxes { get; set; } //Cantidad de Cajas
        public int PltFruitxBoxe { get; set; } //Fruta x Caja
        public string UwoCustomerID { get; set; } //ID De Cliente
        public int OrdID { get; set; } //Numero de Pedido


        public decimal PltWeightNet { get; set; } //Peso Neto
        public decimal PltGrossWeight { get; set; }//Peso Bruto
        public decimal PltDestareWeight { get; set; }//Destare Jaba


        public bool TypeBalance { get; set; }//Saldos 0=No, 1=SI
        public byte TypeOrigin { get; set; }//Procedencia
        public byte TypeQualityPallet { get; set; }//Calidad de Pallet
        public byte TypeTurn { get; set; }//Turnos
        public string TypeDestinyPacking { get; set; }//Destino USA, EUR
        public byte TypeCultive { get; set; }//Cultivo Mango - Palto
        public byte TypeCrop { get; set; }//Tipo Cultivo, Organico, Convencional
        public byte? TypeLine { get; set; }//Linea de Empaque  Linea 1 - 2 
        public int VrtID { get; set; } //Id de Variedad

        public byte TypeStatusCoolingChamber { get; set; }
        public byte TypePresentationPacking { get; set; }

        public int FagIDRepresentative { get; set; } //Id de Fundo Representativo
        public int RcfIDRepresentative { get; set; } //Id de Lote Prod. Representativo
        public byte RePacking { get; set; } //Repacking 1=NO, 2=SI

        public string ZonLocationName { get; set; } // Add lancajima -- Lugar de procedencia
        public byte TypeBsnLine { get; set; } // Add lancajima -- Linea de Negocio

        public int? ChpID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public byte? enabledSAP { get; set; }

        public string RcfIDS { get; set; }

        public virtual List<PrfPackingDetail> itemsDetail { get; set; }
    }
}
