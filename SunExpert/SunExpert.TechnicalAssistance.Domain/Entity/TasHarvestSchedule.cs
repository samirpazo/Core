using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasHarvestSchedule
    {
        //Subiendo
        public int HvsID { get; set; }
        public int CmpID { get; set; }
        public DateTime HvsDate { get; set; }
        public int TypeService { get; set; }
        public int TypeOrigin { get; set; }
        public byte TypeCultive { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCharge { get; set; }
        public int TypeDestination { get; set; }
        public int FltID { get; set; }
        public int PrdID { get; set; }
        public int TypeProcessingPlant { get; set; }
        public byte TypeBaler { get; set; }
        public int GenSuperviceID { get; set; }
        public string Observation { get; set; }
        public int FagID { get; set; }
        public int VrtID { get; set; }
        public int HvsQuantity { get; set; }
        public string HvsStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

        public string HvsAttach { get; set; }
        public virtual List<TasTransport> DetailsTransport { get; set; }
        public virtual List<TasHarvestScheduleForeman> DetailsGenForeman { get; set; }
        public byte? TypeEntryMerchandise { get; set; }
        public byte? TypeNegociation { get; set; }
        public byte? TypeMode { get; set; }
        public byte? TypePriceCategory { get; set; }
    }
}
