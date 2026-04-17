using System;
using System.Collections.Generic;

namespace SunExpert.DinningHall.Domain.Filter
{
    public class DghBalanceDinningRoomFilter
    {
        public int? TypeWorker { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
