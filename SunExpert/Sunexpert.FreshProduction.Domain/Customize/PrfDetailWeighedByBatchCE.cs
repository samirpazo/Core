using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfDetailWeighedByBatchCE
    {
        public int? DwbID { get; set; }
        public int? WbbID { get; set; }
        /* public int? MarID { get; set; } */// antiguo ID de la tabla cabecera
        public int RcfID { get; set; } // nuevo ID de la tabla de referencia
        public double DwbGrossWeight { get; set; }
        public DateTime? DwbDateHour { get; set; }
        public int? DwbPalletNumber { get; set; }
        public int? DwbAmountJabasWeigh { get; set; }
        public double DwbJabaWeight { get; set; }
        public double DwbstretcherWeight { get; set; }
        public double DwbNetWeight { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? SecStatus { get; set; }
        public byte? DwbStatus { get; set; }
        public int? DwbDoorNumber { get; set; }
        public string MarNumberHarvestGuide { get; set; }






    }
}
