using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfTurnWorkerTransferCE
    {
        public int? AgdID { get; set; }
        public int? AgdIDOLD { get; set; }
        public int? TrnID { get; set; }
        public string AgdWorkerName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public DateTime? AgdBeginDate { get; set; }
        public DateTime? AgdEndDate { get; set; }
        public TimeSpan? AgdHoursWorkedReal { get; set; }
    }
}
