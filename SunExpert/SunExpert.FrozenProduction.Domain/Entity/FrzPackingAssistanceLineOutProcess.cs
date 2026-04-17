using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingAssistanceLineOutProcess
    {
        public int PaoID { get; set; }
        public int PggID { get; set; }
        public int PlpId { get; set; }
        public int PgdID { get; set; }
        public int PrsID { get; set; }
        public int NtpID { get; set; }
        public int CtrID { get; set; }
        public int TypeRoll { get; set; }
        public int isTransfer { get; set; }
        public int PawStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int UsrID { get; set; }
        public DateTime? LpmHourInitial { get; set; }
        public DateTime? LpmHourEnd { get; set; }
        public int SecStatus { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrUpdate { get; set; }
        public int TrnID { get; set; }
    }
}
