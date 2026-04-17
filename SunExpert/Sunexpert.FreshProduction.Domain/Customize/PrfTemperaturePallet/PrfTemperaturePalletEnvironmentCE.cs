using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfTemperaturePalletEnvironmentCE
    {
        public int CoeID { get; set; }
        public int? ChaID { get; set; }
        public int? CocID { get; set; }
        public int? PltID { get; set; }
        public decimal? CoeTempEnvir01 { get; set; }
        public decimal? CoeTempEnvir02 { get; set; }
        public decimal? CoeTempEnvir03 { get; set; }
        public TimeSpan? CoeHour { get; set; }
        public DateTime? CoeDate { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
