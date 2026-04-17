using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzDiscardReceptionProcessCE
    {
        public int? DrpID { get; set; }
        public int? FprID { get; set; }
        public DateTime? DrpDate { get; set; }
        public byte? TypeDiscard { get; set; }
        public string TypeDiscardName { get; set; }
        public decimal? DrpDiscardWeight { get; set; }
        public int? DrpAmountJaba { get; set; }
        public byte? DrpStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }

        public virtual FrzProcessRegistrationCE DataProcessRegistration { get; set; }
    }
}
