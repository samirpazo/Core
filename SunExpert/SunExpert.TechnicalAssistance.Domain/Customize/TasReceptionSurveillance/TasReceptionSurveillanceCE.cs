using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasReceptionSurveillanceCE
    {

        public int RcsID { get; set; } //Recepcion ID
        public int HvsID { get; set; } //Nro. Programacion de Cosecha

        public int PrdID { get; set; } //Id de Productor
        public string PrdCardName { get; set; } //Nombre de Productor
        public int FagID { get; set; } //Id de Fundo
        public string FagName { get; set; } //Nombre de Fundo
        public string FagAddres { get; set; } //Direccion de Fundo
        public string ZonName { get; set; }
        public string SzoName { get; set; }
        public int FltID { get; set; } //Id de Lote
        public string FltName { get; set; } //Nombre de Lote
        public string FltCodSenasa { get; set; }
        public int VrtID { get; set; } //ID De Variedad
        public string VrtName { get; set; }
        public byte TypeCrop { get; set; } //Tipo de Cultivo -- Organico - Convencional
        public string TypeCropName { get; set; }
        public byte TypeCultive { get; set; } //Tipo de Cultivo -- Mango, Palto
        public string TypeCultiveName { get; set; }
        public byte TypeDestiny { get; set; } //Tipo  de Destino
        public string TypeDestinyName { get; set; }
        public byte TypeOrigin { get; set; } //Tipo de Procedencia
        public string TypeOriginName { get; set; } //Nombre Procedencia

        public DateTime? RcsDateHarvestSchedule { get; set; } //Fecha Programacion Cosecha
        public DateTime? RcsDateReception { get; set; } //Fecha Recepcion
        public string RcsNumberHarvestGuide { get; set; } //Nro. Guia de Cosecha
        public string RcsNumberReferralGuide { get; set; } //Nro. Guia de Remision
        public string RcsNumberFerralGuideDriver { get; set; } //Nro. Guia Remision Tramsportista
        public string RcsNumberFerralGuideMaterials { get; set; } //Nro Guia Remision Materiales
        public string RcsNumberFerralGuideDriverMaterials { get; set; } //Nro Guia Remision Tramsportista-Materiales

        public string RcsSenasaSeal { get; set; } //Precinto Senasa
        public string RcsSunshineSeal { get; set; } //Precinto Sunshine
        public byte TypeService { get; set; } //Tipo de Servicio
        public string TypeServiceName { get; set; }
        public byte TypeProcessingPlant { get; set; } //Planta Procesadora
        public string TypeProcessingPlantName { get; set; }
        public byte? TypeBaler { get; set; } //Empacadora
        public string TypeBalerName { get; set; }
        public string RcsObservations { get; set; } //Observaciones
        public byte? RcsState { get; set; } //PSeudo Estado
        public byte SecStatus { get; set; }

        public string HvsAttach { get; set; } //Nombre del archivo
        public byte? TypeNegociation { get; set; } //Tipo de Negociacion
        public byte? TypePriceCategory { get; set; } //Tipo de Categoria de Precio
    }
}
