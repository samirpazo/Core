using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfCreatePalletTempMirrorListCE
    {
        /* { text: "Tarima", value: "ScfCode" }, 
                 { text: "Id Pallet", value: "LlpID" },
                 { text: "Lote Prod", value: "RcfID" },
                 { text: "Certificaciones", value: "Certifications" },
                 { text: "Cal", value: "TypeCaliberName" },
                 { text: "# JAB", value: "LlpQuantityJaba" },
                 { text: "Peso (KG)", value: "WeightAverageParihuela" },


                 { text: " ", value: "separator" },


                 { text: "Tarima", value: "ScfCodem" },
                 { text: "Id Pallet", value: "LlpIDm" },
                 { text: "Lote Prod", value: "RcfIDm" },
                 { text: "Certificaciones", value: "Certificationsm" },
                 { text: "Cal", value: "TypeCaliberNamem" },
                 { text: "# JAB", value: "LlpQuantityJabam" },
                 { text: "Peso (KG)", value: "WeightAverageParihuelam" },*/

        //public string ScfCode { get; set; }
        //public int LlpID { get; set; }
        //public string RcfID { get; set; }
        //public string Certifications { get; set; }
        //public string TypeCaliberName { get; set; }
        //public int LlpQuantityJaba { get; set; }
        //public decimal WeightAverageParihuela { get; set; }


        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }

        public string IDChangeFsma { get; set; }
        public DateTime? SecCreate { get; set; }

        public string RcfID { get; set; }

        public int? LlpID { get; set; }
        public int? LlpQuantityJaba { get; set; }
        public byte? TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public byte? TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public string RcfNumberHarvestGuide { get; set; } //Guia de Cosecha
        public decimal? WeightAverageParihuela { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        public string ScfCode { get; set; }
        public string Certifications { get; set; }
        public int StatusM { get; set; }
        public int StatusFsm { get; set; }
    }
}
