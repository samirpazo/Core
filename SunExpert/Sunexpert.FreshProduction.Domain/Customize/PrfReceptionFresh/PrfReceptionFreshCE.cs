using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfReceptionFreshCE
    {
        public int RcfID { get; set; } //PK 
        public string RcfCode { get; set; } //RcfCode samir
        public int? DocEntry { get; set; }
        public int? DocNum { get; set; }
        public string TypeEntryDocumentSap { get; set; }
        public int? RcsID { get; set; } //Recepcion vigilancia ID
        public int? PrdID { get; set; } //Id de Productor
        public string PrdCardCode { get; set; } //CardCode del productor
        public string PrdCardName { get; set; } //Nombre de Productor
        public string PrdCardNameTrue { get; set; } //Nombre de Productor
        public string PrdCardNameResponsable { get; set; }
        public int? FagID { get; set; } //Id de Fundo
        public string FagName { get; set; } //Nombre de Fundo
        public string FagAddres { get; set; } //Direccion de Fundo
        public string FagCode { get; set; } //Codigo de fundo
        public string ZonName { get; set; }
        public string SzoName { get; set; }
        public int? FltID { get; set; } //Id de Lote
        public string FltName { get; set; } //Nombre de Lote
        public string FltCodSenasa { get; set; }
        public int? VrtID { get; set; } //ID De Variedad
        public string VrtName { get; set; }
        public string VrtHelper { get; set; }
        public byte? TypeCrop { get; set; } //Tipo de Cultivo -- Organico - Convencional
        public string TypeCropName { get; set; }
        public string TypeCropHelper { get; set; }
        public byte? TypeCultive { get; set; } //Tipo de Cultivo -- Mango, Palto
        public string TypeCultiveName { get; set; }
        public string TypeCultiveHelper { get; set; }
        public byte? TypeDestiny { get; set; } //Tipo  de Destino
        public string TypeDestinyName { get; set; }
        public byte? TypeOrigin { get; set; } //Tipo de Procedencia
        public string TypeOriginName { get; set; } //Nombre Procedencia

        public DateTime? RcfDateReceptionSurveillance { get; set; } //Fecha Recepcion Vigilancia
        public DateTime? RcsDateHarvestSchedule { get; set; }
        public DateTime? RcfDateReception { get; set; } //Fecha Recepcion
        public string RcfNumberHarvestGuide { get; set; } //Nro. Guia de Cosecha
        public string RcsNumberHarvestGuide { get; set; } //Nro guia de cosecha en vigilancia
        public decimal? RcfWeightGuide { get; set; }
        public string RcfNumberReferralGuide { get; set; } //Nro. Guia de Remision
        public string RcfNumberFerralGuideDriver { get; set; } //Nro. Guia Remision Tramsportista
        public string RcfNumberFerralGuideMaterials { get; set; } //Nro Guia Remision Materiales
        public string RcfNumberFerralGuideDriverMaterials { get; set; } //Nro Guia Remision Tramsportista-Materiales

        public string RcfSenasaSeal { get; set; } //Precinto Senasa
        public string RcfSunshineSeal { get; set; } //Precinto Sunshine
        public byte? TypeService { get; set; } //Tipo de Servicio
        public string TypeServiceName { get; set; }
        public byte? TypeProcessingPlant { get; set; } //Planta Procesadora
        public string TypeProcessingPlantName { get; set; }
        public byte? TypeBaler { get; set; } //Empacadora
        public string TypeBalerName { get; set; }
        public string RcfObservations { get; set; } //Observaciones
        public byte? RcfState { get; set; } //PSeudo Estado
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        public byte? TypeZonLocation { get; set; }
        public string TypeZonLocationName { get; set; }
        public byte? TypeQualityExportation { get; set; }
        public string TypeQualityExportationName { get; set; }
        public byte? TypeAlert { get; set; }
        public string TypeAlertName { get; set; }
        public string TypeAlertColor { get; set; }
        public DateTime? GuideDate { get; set; }

        public int? AmountJabasWeigh { get; set; } // Cantidad de jabas
        public decimal? WbbGrossWeight { get; set; } //Peso bruto
        public decimal? WbbNetWeight { get; set; } //Peso neto
        public decimal? WbbWeightAverage { get; set; } // Peso Promedio Fruta
        public string TypeStateName { get; set; } //Tipos de Estado
        public string TypeStateColor { get; set; }
        public string PrfYuliano { get; set; }
        public int? FrzID { get; set; }
        public byte? TypeShip { get; set; }


        public int? xEstadoS { get; set; }

        //PARA CALIBRADO - Lote descarte
        public decimal? LdhWeightExportable { get; set; }
        public decimal? LdhDiscartTotal { get; set; }
        public int? LdhTransfer { get; set; }
        public string LdhNumberGuideInternal { get; set; }
        public decimal? LdhGrossWeight { get; set; }
        public int? LdhQuantityJabas { get; set; }
        public decimal? LdhWeightCalibrated { get; set; }
        public int? AlbID { get; set; }
        public byte? ZliIgnore { get; set; }
        public int? Sampling { get; set; }
        public int? SamplingFrz { get; set; }
        public string PrsDocumentNumber { get; set; }


        public decimal? RcfWeightTicket { get; set; }


        public byte? TypeCharge { get; set; }
        public string TypeChargeName { get; set; }

        public byte? RcfStatusSap { get; set; }

        public decimal? RcfWeightWash { get; set; }
        public string PrdCardCodeResponsable { get; set; }
        public decimal RcfWeightReturn { get; set; }


        public string Certifications { get; set; }
        public int? JabasWeightAct { get; set; }
        public string Rcfids { get; set; } //lista de id de rcfid para que todos se pongan en traspaso
        public decimal? RfsWeightDiscart { get; set; } //lista de id de rcfid para que todos se pongan en traspaso
        public byte? RfsDevolutionByPay { get; set; } //lista de id de rcfid para que todos se pongan en traspaso
        public int xState { get; set; } //para poder hacer varias cosas en el sp
        public DateTime? TfhDateGuide { get; set; } //para poder hacer varias cosas en el sp
        public string RcfYulianoExt { get; set; } //para poder hacer varias cosas en el sp

        public string HvsAttach { get; set; } // Nombre del Archvo adjunto

        public byte? TypeEntryMerchandise { get; set; }
        public string TypeEntryMerchandiseName { get; set; }

        public decimal RfsWeightBolillo { get; set; }
        public decimal RfsWeightDevolution { get; set; }
        public decimal RcfCalibratedQuantity { get; set; }
        public int? RehID { get; set; }
        public int? status { get; set; }
        public int? UserID { get; set; }
        //public int? xDValue { get; set; }
        public byte? AlbStatusSap { get; set; }
        public byte? ReadyToUploadSap { get; set; }
        public string RcfObservationsReception { get; set; }
        public string TypeStatusLotReceptionName { get; set; }
        public byte? TypeStatusLotReception { get; set; }
        public string CmaName { get; set; }
        public int? AlsID { get; set; }
        public byte? AlsStatusSap { get; set; }
        
        public byte? TypeNegociation { get; set; }
        public string TypeNegociationName { get; set; }
        public byte? TypePriceCategory { get; set; }       
    }
}
