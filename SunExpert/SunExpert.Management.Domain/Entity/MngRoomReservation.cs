using System;

namespace SunExpert.Management.Domain
{
    public class MngRoomReservation
    {
        public int RsvID { get; set; }
        public int RsvRoom { get; set; }
        public DateTime? RsvDate { get; set; }
        public TimeSpan? RsvStartTime { get; set; }
        public TimeSpan? RsvEndTime { get; set; }
        public string RsvObservation { get; set; }
        public int? NtpID { get; set; }
        public int? RsvPersonQuantity { get; set; }
        public byte? RsvStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
