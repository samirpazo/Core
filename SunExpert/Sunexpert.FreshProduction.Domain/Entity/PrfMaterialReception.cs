using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfMaterialReception
    {
        public int MarID { get; set; }
        public int RcsID { get; set; }

        public int HvsID { get; set; }
        public DateTime? MarDateReceptionMaterial { get; set; }
        public TimeSpan? MarTimeEntry { get; set; }
        public string MarNumberHarvestGuide { get; set; }
        public string MarNumberReferralGuide { get; set; }
        public string MarNumberFerralGuideDriver { get; set; }
        public string MarNumberFerralGuideMaterials { get; set; }
        public string MarNumberFerralGuideDriverMaterials { get; set; }
        public string MarSunshineSeal { get; set; }
        public string MarSenasaSeal { get; set; }
        public DateTime? MarDateHarvestSchedule { get; set; }
        public DateTime? MarDateReception { get; set; }
        public byte? TypeProcessingPlant { get; set; }
        public byte? TypeBaler { get; set; }
        public string MarObservations { get; set; }
        public int MarHarvestedCotsQuantity { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public byte? SecStatus { get; set; }
        public byte? MarStatus { get; set; }
        public byte? MarState { get; set; }
        public byte? MarAddHeavy { get; set; }

        public byte? MarDestiny { get; set; }
        public byte? MarZone { get; set; }
        public byte? TypeCrop { get; set; }
        public int? PrdID { get; set; }
        public int? FagID { get; set; }
        public int? FltID { get; set; }
        public int? VrtID { get; set; }

        public byte? TypeCultive { get; set; } // tipo de cultivo
        public byte? TypeDestiny { get; set; }
        public int ZonID { get; set; }

        public virtual List<PrfMaterialReceptionGang> DataReceptionGang { get; set; }
        public virtual List<PrfMaterialReceptionTransport> DataReceptionTransport { get; set; }





    }
}
