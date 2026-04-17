using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberReEntryCE
    {
        public int? CreID { get; set; }
        public int? RepID { get; set; }
        public int? TypePallet { get; set; }
        public int? CdtWarehouses { get; set; }
        public int? TypeCultive { get; set; }
        public string VrtDescription { get; set; }
        public int? VrtID { get; set; }
        public byte? CreStatus { get; set; }


        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }




        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCutName { get; set; }
        public string TypePackingName { get; set; }
        public int? PalletGroupID { get; set; }
        public int? NumberBoxes { get; set; }
        public string CumNombre { get; set; }
        public decimal? WeightNetBoxes { get; set; }
        public decimal? WeightNetPallet { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public string DateIncome { get; set; }
        public string HourIncome { get; set; }
        public int? CumID { get; set; }
        public int? TypeCut { get; set; }
        public int? TypePacking { get; set; }
        public int? TypeCrop { get; set; }
        public string TypePalletName { get; set; }
        public string TypePlantName { get; set; }
        public string TraceabilityID { get; set; }
        public int? IsObserved { get; set; }
        public string CbdBrans { get; set; }
        public string CreObservation { get; set; }
        public string TypeObservationName { get; set; }
        public int? TypeObservation { get; set; }
        public int? CbdID { get; set; }



    }
}
