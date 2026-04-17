using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasGroupConfigSaveCE
    {
        public List<ItemsProdGroupConfig> ItemsProdGroupConfig { get; set; }
        public List<string> Days { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountDiscard { get; set; }
        public byte TypePrice { get; set; }
        public byte TypeCurrency { get; set; }
        public byte TypeCultive { get; set; }
        public int NumberWeeksYear { get; set; }
        public decimal CfpAmountBolillo { get; set; }
        public decimal CfpAmountDevolution { get; set; }

        public int? CtgID { get; set; }

    }

    public class ItemsProdGroupConfig
    {
        public int PrdID { get; set; }
        public string PrdCardCode { get; set; }
        public string PrdCardName { get; set; }
    }

}
