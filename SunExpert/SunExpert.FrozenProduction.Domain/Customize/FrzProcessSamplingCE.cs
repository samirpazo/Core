using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzProcessSamplingCE
    {
        public int PcsID { get; set; }
        public byte? TypeCultive { get; set; }
        public int? ClpID { get; set; }
        public int? PchID { get; set; }
        public int? TurnID { get; set; }
        public int? CecID { get; set; }
        public byte? TypeCut { get; set; }
        public string PcsTimeBegin { get; set; }
        public string PcsTimeEnd { get; set; }
        public decimal PcsPpa { get; set; }
        public decimal PcsPpb { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCutName { get; set; }
        public string LncDescription { get; set; }
        public string CecName { get; set; }
        public int? DtbID { get; set; }
        public int? RcfID { get; set; }


        public string TypeCultiveName1 { get; set; }

        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public byte? TypeTurn { get; set; }

        public virtual List<FrzProcessSamplingDetail> FrzProcessSamplingDetail { get; set; }

        //
        public string DtbJuliano { get; set; }
        public int? RcfIDN { get; set; }
        public byte? TypeCrop { get; set; }
        public int? VrtID { get; set; }
        public int? TypeFrozenCategory { get; set; }
        public int? PrsID { get; set; }
        public byte? TypePalletMate { get; set; }
        public byte? TypeDestiny { get; set; }
        public int? DlpQuantity { get; set; }
        public int? LpcQuantityJaba { get; set; }

        public string RcfDate { get; set; }

        public int? DiscartVP { get; set; }
        public int? DiscartCork { get; set; }

        public string CttName { get; set; }
        public int? JabasResiduaryV { get; set; }
        public int? JabasResiduaryCK { get; set; }
        public int? CttID { get; set; }
        public int? PchPeriodo { get; set; }
        public decimal? TotalDefectsWeight { get; set; }
        public decimal? SAverageWeightJabaN { get; set; }
        public decimal? TotalPeriodDefectsWeight { get; set; }
        public decimal? PeriodWeightDifference { get; set; }

    }
}
