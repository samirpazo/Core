using System;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class DghReservationNewPersonCE
    {
        public int RnpID { get; set; }
        public DateTime RnpReservationDate { get; set; }
        public byte TypeConsumition { get; set; }
        public byte? TypeCost { get; set; }
        public int CceID { get; set; }
        public int BslID { get; set; }
        public int NtpID { get; set; }
        public int PrsID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string TypeConsumitionName { get; set; }
        public string TypeCostName { get; set; }
        public string CceName { get; set; }
        public string BslName { get; set; }
    }
}
