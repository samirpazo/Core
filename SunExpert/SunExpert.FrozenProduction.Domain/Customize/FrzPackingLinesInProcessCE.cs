using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingLinesInProcessCE
    {
        public int PliID { set; get; }
        public int? PklID { set; get; }
        public int? PggID { set; get; }
        public int? TrnID { set; get; }
        public DateTime? SecCreate { set; get; }
        public int? UsrID { set; get; }
        public DateTime? DateBegin { set; get; }
        public DateTime? DateEnd { set; get; }
        public int? TypeCultive { set; get; }
        public int? SecStatus { set; get; }
        public string PklDescription { set; get; }
        public int? numberPerson { set; get; }
        public FrzPackingLineInPeriodsCE Period { set; get; }

        public int? isRepacking { set; get; }
        public int? PliState { set; get; }
        public int? CecID { set; get; }
        public string TypeTurnName { set; get; }
    }
}
