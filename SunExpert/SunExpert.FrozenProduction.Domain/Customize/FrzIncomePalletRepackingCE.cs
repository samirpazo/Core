using System;
using SunExpert.General.Domain;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzIncomePalletRepackingCE
    {
        public int? FprID { get; set; }
        public int? PapID { get; set; }
        public int? CumID { get; set; }
        public int? NumberBoxes { get; set; }
        public int? TypePacking { get; set; }
        public decimal? WeightNetBoxes { get; set; }
        public byte? FprStatus { get; set; }


        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }


        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public string DateIncome { get; set; }
        public string HourIncome { get; set; }
        public string CumNombre { get; set; }

        public string DetailsTraceabilityID { get; set; }
        public int? PwpID { get; set; }
        public string TraceabilityID { get; set; }
        public int? TrnID { get; set; }
        public int? PliID { get; set; }
        public int? TypeSend { get; set; }
        public byte? TypeMotiveRepacking { get; set; }
        public int? PalletGroupID { get; set; }
        public string TypeMotiveRepackingName { get; set; }
        public string RcfIDs { get; set; }
        public int? CbdID { get; set; }
        public string CbdBrans { get; set; }
        public string VrtDescription { get; set; }
        public string TypeCutName { get; set; }
        public string TypePackingName { get; set; }
        public string CecDescription { get; set; }
        public int? TotalBox { get; set; }
        public string TypeCultiveName { get; set; }
        public string TcpDescription { get; set; }
        public string StateFinalName { get; set; }
        public string Observation { get; set; }
        public int? TypeCultive { get; set; }
        public int? CecID { get; set; }
        public int? VrtID { get; set; }
        public int? TypeCut { get; set; }
        public int? StateFinal { get; set; }
        public int? TypeVariant { get; set; }
        public int? TypeProduction { get; set; }
        public FrzPackingLineInPeriodsCE Period { get; set; }
        public int? PipID { get; set; }
        public string TypeProductionName { get; set; }
        public string TypeVariantName { get; set; }
        public int? ClientID { get; set; }

        public GenDefinitionDetailCE TypePackingObject { get; set; }
    }
}
