using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberDispatchPickingCE
    {
        public int? DbdID { get; set; }
        public int? CppID { get; set; }
        public int? PppID { get; set; }
        public int? CumID { get; set; }
        public int? NumberBox { get; set; }
        public decimal? WeightNet { get; set; }
        public decimal? WeightGross { get; set; }
        public DateTime? DbdDateIncome { get; set; }
        public string CodeCorrelative { get; set; }
        public int? TypeDispatch { get; set; }
        public int? CdtWarehouses { get; set; }
        public int? CdtID { get; set; }


        // detalle
        public int? DbpID { get; set; }
        public int? CpdID { get; set; }
        public int? PpdID { get; set; }
        public int? CipID { get; set; }
        public int? PapID { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public int? TypeCut { get; set; }
        public int? TypePacking { get; set; }
        public int? VrtID { get; set; }
        public int? TraceabilityID { get; set; }
        public int? TotalBox { get; set; }
        public int? TotalNetWeight { get; set; }
        public int? PalletGroupID { get; set; }
        public int? CbdID { get; set; }
        public int? IsObserved { get; set; }
        public int? TypeObservation { get; set; }
        public string DbpObservation { get; set; }
        public DateTime? DbpDateDispatch { get; set; }





        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public List<int> ListPalletDispatch { get; set; }
    }
}
