using System;

namespace SunExpert.DinningHall.Domain.Entity
{
    public class DghReservationNewPerson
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
    }
}
