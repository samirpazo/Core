using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnHouseHoldAllowanceCE
    {
        public int? HacID { get; set; }
        public System.DateTime CtrAdmissionDate { get; set; }
        public Nullable<System.DateTime> HacPayDate { get; set; }
        public byte HacChildrenQuantity { get; set; }
        public string HacObservation { get; set; }
        public string WkrName { get; set; }
        public int? WkrID { get; set; }
        public int? CtrID { get; set; }
        public int? CtrStatus { get; set; }
        public byte? SecStatus { get; set; }
        public string PrsDocumentNumber { get; set; }
        public int? TypePayroll { get; set; }
        public Nullable<byte> HacException { get; set; }
        public int EdadAsignacionFamiliar { get; set; }
        public int EdadAsignacionFamiliarExcepcion { get; set; }
        public Nullable<System.DateTime> CtrBeginDate { get; set; }
        public Nullable<System.DateTime> CtrEndDate { get; set; }
        public string CtrStatusName { get; set; }
    }
}
