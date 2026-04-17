using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzTechnicalspecificationsByCultiveCE
    {
        public int? fsaId { get; set; }
        public DateTime? FsaDate { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypEspecifications { get; set; }
        public string TypEspecificationsName { get; set; }

        public byte? FsaStatus { get; set; }
        public int? DefIDID { get; set; }
        public decimal? FsaMaxValue { get; set; }
        public decimal? FsaMinValue { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
