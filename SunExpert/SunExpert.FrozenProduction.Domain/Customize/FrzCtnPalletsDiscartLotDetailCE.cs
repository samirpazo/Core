using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnPalletsDiscartLotDetailCE
    {
        public int? DldID { get; set; }
        public int? PdlID { get; set; }
        public int? DldQuantityJaba { get; set; }
        public decimal? DldWeightPalletGross { get; set; }
        public decimal? DldWeightPalletNet { get; set; }

        public int? RcfID { get; set; }
        public int? PcsID { get; set; }
        public int? DldState { get; set; }

        public int? PdlTypeDiscart { get; set; }
        public string DedDescription { get; set; }


        public int? LlpID { get; set; }
        public int? RcdIDRepresentative { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }
        public string TypeCropName { get; set; }
        public int? LlpQuantityJaba { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public decimal? LlpWeightOriginalNet { get; set; }
        public decimal? LlpWeightOriginalGross { get; set; }
        public int? LlpCorrelative { get; set; }






        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        //
        public int PrsID { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }


        public string PrfYuliano { get; set; }
        public string ZonName { get; set; }
        public string TypeZonLocationName { get; set; }
        public string RcfDateReception { get; set; }
        public string RcfDateCalibrated { get; set; }
        public decimal? DryMaterial { get; set; }

        public decimal? LlpWeight { get; set; }

        public byte? TypeCultive { get; set; }


    }
}
