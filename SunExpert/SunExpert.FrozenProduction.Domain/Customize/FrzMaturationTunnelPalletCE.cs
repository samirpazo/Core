using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzMaturationTunnelPalletCE
    {
        public int? MtpID { get; set; }
        public int? LlpID { get; set; }
        public int? RcfID { get; set; }
        public decimal? MtpWeight { get; set; }
        public byte? TypeMaturation { get; set; }
        public byte? TypeSampling { get; set; }
        public string RcfNumberHarvestGuide { get; set; }
        public int? FtmID { get; set; }
        public string TypeDestinyName { get; set; }
        public decimal? MtpTemperatureBegin { get; set; }
        public decimal? MtpTemperatureEnd { get; set; }
        public decimal? MtpEthyleneHour { get; set; }
        public DateTime? MtpDateBegin { get; set; }
        public DateTime? MtpDateEnd { get; set; }
        public byte? MtpStatus { get; set; }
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
        public decimal? LlpWeightOriginalGross { get; set; }
        public decimal? LlpWeightOriginalNet { get; set; }
        public byte? EditMtpWeight { get; set; } // campo de filtro y busqueda


        public int? FtsID { get; set; }
        public string FtsName { get; set; }
        public int? LlpQuantityJaba { get; set; }

        // FILTRO DAVID 
        public byte? sampling { get; set; }

        //Juliano
        public string PrfYuliano { get; set; }
        public byte? LlpIsSaldo { get; set; }

        public byte? LlpOrigintc { get; set; }//si es = 2 es porque es puchito
        public byte? LlpIsPartition { get; set; } //si es 1=es porque se armo de una pariticion
        public int? MtpPosition { get; set; }
        //public TimeSpan? MtpMinute { get; set; }
        //public  int? MtpMinuteNew { get; set; }

        public string MtsDescription { get; set; }
        public decimal? LlpWeight { get; set; }
        public DateTime? LlpDateEntryTunnelInitial { get; set; }
        public string FtmDescription { get; set; }
        public string LlpIDDetail { get; set; } //detalles de parihuela que ha sido unida


        public int? MtpDayNew { get; set; }

        public decimal? MtpDayNewDecimal { get; set; }
        public DateTime? MtpDateNewBegin { get; set; }
        public DateTime? MtpDateNewEnd { get; set; }

        public int? TcaID { get; set; }
        public byte? xFlag { get; set; }

        public byte? LlpBalancePartition { get; set; }

        public int? DaysHarvestSchedule { get; set; }
        public int? DaysReception { get; set; }


        public byte? TypePallet { get; set; }


        public byte? TypeCustomerGroup { get; set; }//samir
        public string TypeCustomerGroupName { get; set; }//samir

        public int? LlpCorrelative { get; set; }

        public int? DaysStateActual { get; set; }

        public int? DaysInReception { get; set; }

        public int? DaysMaturation { get; set; }
        public int? DaysConserving { get; set; }

        public int? DaysMaturo { get; set; }
        public int? MtpWeek { get; set; }
        public int? MtpBatch { get; set; }
        public int? MapID { get; set; }
        public int? McpID { get; set; }
    }
}
