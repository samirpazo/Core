using System;
using System.Collections.Generic;

namespace SunExpert.Management.Domain
{
    public partial class MngAccessHistory
    {
        public MngAccessHistory()
        {
            this.MngAccessTemperature = new HashSet<MngAccessTemperature>();
        }

        public int MahID { get; set; }
        public Nullable<byte> TypeError { get; set; }
        public string MahMessage { get; set; }
        public Nullable<System.DateTime> MahDate { get; set; }
        public Nullable<int> NtpID { get; set; }
        public Nullable<int> WkrID { get; set; }
        public string NtpName { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public string TypePersonDocumentText { get; set; }
        public string PrsDocumentNumber { get; set; }
        public Nullable<int> CtrID { get; set; }
        public Nullable<int> UsrID { get; set; }
        public string UsrName { get; set; }
        public byte MahAttendanceRegistry { get; set; }
        public byte MahTemperatureRegistry { get; set; }
        public decimal MahTemperature { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }
        public virtual ICollection<MngAccessTemperature> MngAccessTemperature { get; set; }
    }
}
