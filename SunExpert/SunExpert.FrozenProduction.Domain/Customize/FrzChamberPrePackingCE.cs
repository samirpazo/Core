using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberPrePackingCE
    {
        public int CppID { get; set; }
        public int? PapID { get; set; }
        public DateTime? CppDateCreate { get; set; }
        public int? CumID { get; set; }
        public int? numberShipment { get; set; }
        public int? versionnumber { get; set; }
        public int? TypePacking { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeCrop { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrID { get; set; }
        public int? TypeCut { get; set; }
        public string reasonChange { get; set; }
        public int? SecStatus { get; set; }
        public virtual List<FrzChamberPrePackingDetailCE> ListPackingDetails { get; set; }
        public virtual List<FrzChamberIncomePalletDetailCE> ListIncomeDetails { get; set; }
        public virtual List<FrzChamberPrePackingCustomersCE> ListClient { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypePackingName { get; set; }
        public string CumName { get; set; }
        public string TypeCutName { get; set; }
        public string CppDateCreateString { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public int? CppCorrelative { get; set; }
        public byte? IsPicking { get; set; }
        public byte? IsDispatch { get; set; }

        public string TraceabilityID { get; set; }
        public int? PalletGroupID { get; set; }
        public string PalletGroupIDName { get; set; }
        public int? NumberBox { get; set; }
        public int? CmaID { get; set; }
        public FrzChamberPrePackingDispatchCE ChamberGuide { get; set; }
        public string VrtDescription { get; set; }
        public string TraceabilityIDs { get; set; }
    }
}
