using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfReceptionFresh
    {
        //Reception Fresh
        public int RcfID { get; set; } //PK
        public byte? RcfState { get; set; } //PSeudo Estado
        public DateTime? RcfDateReception { get; set; } //Fecha Recepcion de Frescos



        public int RcsID { get; set; } //Recepcion ID
        public string RcfNumberHarvestGuide { get; set; } //Nro. Guia de Cosecha
        public decimal RcfWeightGuide { get; set; } //Nro. Guia de Cosecha
        public string RcfNumberReferralGuide { get; set; } //Nro. Guia de Remision
        public string RcfNumberFerralGuideDriver { get; set; } //Nro. Guia Remision Tramsportista
        public string RcfNumberFerralGuideMaterials { get; set; } //Nro Guia Remision Materiales
        public string RcfNumberFerralGuideDriverMaterials { get; set; } //Nro Guia Remision Tramsportista-Materiales
        public string RcfSenasaSeal { get; set; } //Precinto Senasa
        public string RcfSunshineSeal { get; set; } //Precinto Sunshine
        public DateTime? RcfDateReceptionSurveillance { get; set; } //Fecha Programacion Cosecha

        public string RcfObservations { get; set; } //Observaciones

        public int RcfHarvestedCotsQuantity { get; set; } //Cantidad Cosechada Real = Total(Suma de todas las Cuadrillas)
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public byte TypeService { get; set; }
        public byte TypeOrigin { get; set; }
        public byte TypeCrop { get; set; } //Tipo de Cultivo -- Organico - Convencional
        public byte TypeCultive { get; set; } //Tipo de Cultivo -- Mango, Palto
        public byte TypeDestiny { get; set; } //Tipo  de Destino
        public int TypeProcessingPlant { get; set; } //Planta Procesadora
        public byte? TypeBaler { get; set; } //Empacadora
        public int PrdID { get; set; } //Id de Productor
        public int FagID { get; set; } //Id de Fundo
        public int FltID { get; set; } //Id de Lote
        public int VrtID { get; set; } //ID De Variedad




        public byte? TypeZonLocation { get; set; }
        public byte? TypeQualityExportation { get; set; }
        public float WbbGrossWeight { get; set; }
        public byte? TypeAlert { get; set; }

        public DateTime? GuideDate { get; set; }
        //public string PrfYuliano { get; set; }

        //public byte closeLot { get; set; }

        //Detalle Cuadrillas Asignadas
        public virtual List<PrfReceptionFreshGang> itemsGang { get; set; }
        //Detalle Vehiculos asignados
        public virtual List<PrfReceptionFreshTransport> itemsVehicle { get; set; }


        public decimal RcfWeightTicket { get; set; }

        public byte? TypeEntryMerchandise { get; set; }

        public string RcfObservationsReception { get; set; }
        public byte? TypeStatusLotReception { get; set; }
        public byte? TypeNegociation { get; set; }
        public byte? TypePriceCategory { get; set; }
    }
}
