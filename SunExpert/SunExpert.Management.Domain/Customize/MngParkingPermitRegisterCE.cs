using System;

namespace SunExpert.Management.Domain.Customize
{
    public class MngParkingPermitRegisterCE
    {
        public int PprID { get; set; }
        public int? PkpID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public DateTime? DateIncome { get; set; }
        public DateTime? DateExitLunch { get; set; }
        public DateTime? DateIncomeLunch { get; set; }
        public DateTime? DateExit { get; set; }
        public byte? PprStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public string NtpName { get; set; }
        public string DateIncomeString { get; set; }
        public string DateExitLunchString { get; set; }
        public string DateIncomeLunchString { get; set; }
        public string DateExitString { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public string LicensePlate { get; set; }
        public DateTime @Date { get; set; }
    }
}
