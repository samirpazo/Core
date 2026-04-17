using System;

namespace SunExpert.Management.Domain
{
    public class MngAccessHistoryCE
    {
        public int MahID { get; set; }
        public int ActID { get; set; }
        public byte TypeError { get; set; }
        public byte RegisterHistory { get; set; }
        public byte TypePersonDocument { get; set; }
        public string MahMessage { get; set; }
        public DateTime? MahDate { get; set; }
        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }
        public byte MahTemperatureRegistry { get; set; }
        public decimal MahTemperature { get; set; }
        public byte MahAttendanceRegistry { get; set; }
        public byte SecStatus { get; set; }
        public int NtpID { get; set; }
        public int PrsID { get; set; }
        public int WkrID { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public string NtpName { get; set; }
        public DateTime? NtpBirthDate { get; set; }
        public byte? TypeSex { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string TypePersonDocumentText { get; set; }
        public int CtrID { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public byte StatusPerson { get; set; }
        public int UsrID { get; set; }
        public string UsrName { get; set; }
        public byte? TypeControlAccess { get; set; }
        public string Search { get; set; }

    }
}
