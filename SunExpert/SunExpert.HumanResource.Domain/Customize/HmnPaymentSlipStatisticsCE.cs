using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnPaymentSlipStatisticsCE
    {
        public int RecordTotal { get; set; }
        public int ConfirmedCount { get; set; }
        public int PendingCount { get; set; }
        public decimal ConfirmationRate { get; set; }
        public int EmployeeDown { get; set; }
    }
}
