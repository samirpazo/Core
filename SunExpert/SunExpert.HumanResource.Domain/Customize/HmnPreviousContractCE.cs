using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnPreviousContractCE
    {
        public int PrvcID { get; set; }
        public string Document { get; set; } 
        public string Name { get; set; }
        public string Address { get; set; }
        public string District { get; set; }
        public string Province { get; set; }
        public string Department { get; set; }
        public string Campaign { get; set; }
        public DateTime? CampaignStartDate { get; set; }
        public DateTime? CampaignEndDate { get; set; } 
        public DateTime? FromDate { get; set; } 
        public DateTime? ToDate { get; set; } 
        public decimal? Amount { get; set; } 
        public string AmountInWords { get; set; }
        public string Occupation { get; set; } 
        public string SupervisorPosition { get; set; } 
        public string Area { get; set; } 
        public string Management { get; set; }
        public string Functions { get; set; }
        public int? Day { get; set; } 
        public string Month { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        //public int? UsrUpdateID { get; set; }
        //public DateTime? SecUpdate { get; set; }

    }
}
