using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnAssignBusPersonCE
    {
        public int AbpID { get; set; }
        public int PrsID { get; set; }

        //ID DEL BUS
        public int BscID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public string PrsDocumentNumber { get; set; }
        public string FullName { get; set; }
        public string AreName { get; set; }
        public string BusName { get; set; }
        public string TypeSexName { get; set; }
        public string TypeSituationName { get; set; }
        public string TypeAssign { get; set; }
        public DateTime AbpStartDate { get; set; }
        public DateTime AbpEndDate { get; set; }
        public string AbpStartDateText { get; set; }
        public string AbpEndDateText { get; set; }
    }
}
