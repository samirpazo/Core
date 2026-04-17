using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnWorkerAllowance
    {
        public HmnWorkerAllowance()
        {
            this.HmnMedicRest = new HashSet<HmnMedicRest>();
        }

        public int WacID { get; set; }
        public int WkrID { get; set; }
        public int CtrID { get; set; }
        public string WacBullotNumber { get; set; }
        public byte TypeWorkerAllowance { get; set; }
        public System.DateTime? WacBeginDate { get; set; }
        public System.DateTime? WacEndDate { get; set; }
        public int WacTotalDays { get; set; }
        public int WacTotalHours { get; set; }
        public Nullable<byte> TypeGroup { get; set; }
        public byte TypeIncident { get; set; }
        public decimal WacOtherExpense { get; set; }
        public string WacFileNumber { get; set; }
        public string WacObservation { get; set; }
        public byte WacStatus { get; set; }
        public int UsrID { get; set; }
        public Nullable<System.DateTime> WacStartTime { get; set; }
        public Nullable<System.DateTime> WacFinalTime { get; set; }
        public Nullable<byte> TypeDeduct { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string WacPersonResponsability { get; set; }
        public virtual ICollection<HmnMedicRest> HmnMedicRest { get; set; }
    }
}
