using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnPalletsDiscartLotCE
    {
        public int? PdlID { get; set; }
        public int? TypePallet { get; set; }
        public int? PdlTypeDiscart { get; set; }
        public string TypeDiscartN { get; set; }

        public int? QuantityJabaD { get; set; }
        public int? QuantityJabaD1 { get; set; }
        public int? RcfID { get; set; }
        public int? DldQuantityJaba { get; set; }
        public decimal? DldWeightPalletGross { get; set; }
        public decimal? DldWeightPalletNet { get; set; }
        public int? DldID { get; set; }

        public int? SumDldQuantityJaba { get; set; }
        public decimal? LpsWeightPalletNet { get; set; }
        public decimal? LpsWeightPalletGross { get; set; }
        public string TypeCultiveName1 { get; set; }
        public decimal? LlpWeight { get; set; }
        public decimal? LlpWeightOriginalNet { get; set; }


        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
