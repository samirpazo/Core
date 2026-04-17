using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzMaturationChamberPalletCE
    {
        public int? McpID { get; set; }
        public int? LlpID { get; set; }
        public int? RcfID { get; set; }
        public decimal? McpWeight { get; set; }
        public int? CchID { get; set; }
        public string TypeDestinyName { get; set; }
        public DateTime? McpDateBegin { get; set; }
        public DateTime? McpDateEnd { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        //
        public byte? TypeSelectionFrozen { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public byte? TypeFrozenCategory { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }


        public int? FtsID { get; set; }
        public string FtsName { get; set; }
        public int? LlpQuantityJaba { get; set; }


        public byte? LlpOrigintc { get; set; }//si es = 2 es porque es puchito
        public byte? LlpIsPartition { get; set; } //si es 1=es porque se armo de una pariticion
        public int? McpPosition { get; set; }
        //public TimeSpan? McpMinute { get; set; }
        //public int? McpMinuteNew { get; set; }
        public string MtsDescription { get; set; }
        public decimal? LlpWeight { get; set; }
        public DateTime? LlpDateEntryChamberInitial { get; set; }
        public string CchName { get; set; }
        public string LlpIDDetail { get; set; } //detalles de parihuela que ha sido unida

        public int? McpDayNew { get; set; }
        public decimal? McpDayNewDecimal { get; set; }
        public DateTime? McpDateNewBegin { get; set; }
        public DateTime? McpDateNewEnd { get; set; }
        public byte? LlpBalancePartition { get; set; }


        public int? DaysHarvestSchedule { get; set; }
        public int? DaysReception { get; set; }

        public decimal? LlpWeightOriginalNet { get; set; }
        public decimal? LlpWeightOriginalGross { get; set; }

        public byte? TypePallet { get; set; }

        public string Certifications { get; set; }


        public byte? TypeCustomerGroup { get; set; }
        public string TypeCustomerGroupName { get; set; }

        public int? LlpCorrelative { get; set; }

        public int? CustomerGroup { get; set; }

        public int? DaysStateActual { get; set; }

        public int? DaysInReception { get; set; }

        public int? DaysMaturation { get; set; }
        public int? DaysConserving { get; set; }

        public int? DaysMaturo { get; set; }
    }
}
