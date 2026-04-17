using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzLotProductionSelectionPalletSendCE
    {
        public int LlpID { get; set; }
        public DateTime? LlpDate { get; set; }
        public string LlpName { get; set; }
        public string PrfYuliano { get; set; }
        public int? RcfID { get; set; }
        public string RcfIDName { get; set; }
        public string RcfNumberHarvestGuide { get; set; }
        public byte? TypeSelectionFrozen { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public byte? TypeFrozenCategory { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public int? LlpQuantityJaba { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public byte? LlpState { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public byte? TypePalletMate { get; set; }

        public decimal? LlpWeight { get; set; }
        public decimal? LlpWeightOriginalNet { get; set; }
        public decimal? LlpWeightOriginalGross { get; set; }
        public int? FtsID { get; set; }

        //samir
        public string FtsName { get; set; }
        public byte? TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }

        public byte? LlpBalancePartition { get; set; }


        public DateTime? LlpDatePartition { get; set; }

        //
        public byte? PprOrigin { get; set; }
        public int? PprOriginID { get; set; }

        public int? RcfIDRepresentative { get; set; }
        //public string LpsIDName { get; set; }

        public int? LlpCorrelative { get; set; }
        public byte? LlpOriginStage { get; set; }

        public int? CumId { get; set; }

        public string CumNombre { get; set; }

        public byte? TypeTurn { get; set; }

        public DateTime? FfsDateSampling { get; set; }
        public decimal? SumLlpWeight { get; set; }
        public decimal? SumLlpWeightTN { get; set; }
        public string StateProccess { get; set; }
        public string LpsSurplus { get; set; }
        public string TypeZonName { get; set; }
        public Decimal? BrixValue { get; set; }
        public byte? TypeCategoryFrozen { get; set; }
        public string TypeCategoryFrozenFullName { get; set; }
    }
}
