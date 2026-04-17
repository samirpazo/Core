using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasReceptionSurveillance
    {

        //Reception Surveillance
        public int RcsID { get; set; } //Recepcion ID
        public int HvsID { get; set; } //Nro. Programacion de Cosecha
        public string RcsNumberHarvestGuide { get; set; } //Nro. Guia de Cosecha
        public string RcsNumberReferralGuide { get; set; } //Nro. Guia de Remision
        public string RcsNumberFerralGuideDriver { get; set; } //Nro. Guia Remision Tramsportista
        public string RcsNumberFerralGuideMaterials { get; set; } //Nro Guia Remision Materiales
        public string RcsNumberFerralGuideDriverMaterials { get; set; } //Nro Guia Remision Tramsportista-Materiales
        public string RcsSenasaSeal { get; set; } //Precinto Senasa
        public string RcsSunshineSeal { get; set; } //Precinto Sunshine
        public DateTime? RcsDateHarvestSchedule { get; set; } //Fecha Programacion Cosecha
        public DateTime? RcsDateReception { get; set; } //Fecha Recepcion
        public string RcsObservations { get; set; } //Observaciones
        public byte? RcsState { get; set; } //PSeudo Estado
        public int RcsHarvestedCotsQuantity { get; set; } //Cantidad Cosechada Real = Total(Suma de todas las Cuadrillas)
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }



        //Datos Programacion de Cosecha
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

        //Detalle Cuadrillas Asignadas
        public virtual List<TasReceptionSurveillanceGang> itemsGang { get; set; }
        //Detalle Vehiculos asignados
        public virtual List<TasReceptionSurveillanceTransport> itemsVehicle { get; set; }
        public byte? TypeNegociation { get; set; } //Tipo de Negociacion
        public byte? TypePriceCategory { get; set; } //Tipo de CATEGORIA DE PRECIO

    }
}
