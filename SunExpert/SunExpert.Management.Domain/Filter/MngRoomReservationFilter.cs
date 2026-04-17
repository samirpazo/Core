using System;

namespace SunExpert.Management.Domain.Filter
{
    public class MngRoomReservationFilter
    {
        public DateTime? RsvDateBegin { get; set; }
        public DateTime? RsvDateEnd { get; set; }
        public byte? IsAdmin { get; set; }
        public int? NtpID { get; set; }

    }
}
