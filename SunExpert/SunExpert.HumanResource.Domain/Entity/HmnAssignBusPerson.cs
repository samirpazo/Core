using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnAssignBusPerson
    {
        public int AbpID { get; set; }

        public int PrsID { get; set; }

        //ID DEL BUS
        public int BscID { get; set; }
        public int SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public byte AbpIsIndefinite { get; set; }
        public DateTime AbpStartDate { get; set; }
        public DateTime AbpEndDate { get; set; }


    }
}
