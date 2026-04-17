namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnPaymentSlipConsolidated
    {
        public string PspWeek { get; set; }
        public int RecordTotal { get; set; }
        public int ConfirmedCount { get; set; }
        public int PendingCount { get; set; }
        public decimal ConfirmationRate { get; set; }
        public int EmployeeDown { get; set; }
    }
}
