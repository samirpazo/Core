using System;

namespace SunExpert.Sale.Domain
{
    public class SleCriteriaCollection
    {
        public int CrcID { get; set; }
        public string ClientID { get; set; }
        public byte? TypeBoarding { get; set; }
        public byte? TypeCurrency { get; set; }
        public Decimal? CrcAdvanceCurrency { get; set; }
        public int CraID { get; set; }
        public int CrcDayAdvance { get; set; }
        public int CrcDayResidue { get; set; }
        public byte? TypeBill { get; set; }
        public byte? CrcStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public Decimal? SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public Decimal? SecUpdate { get; set; }

    }
}
