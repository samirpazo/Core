using System;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class MealTypeDetailCE
    {
        public int MtdID { get; set; }
        public int MltID { get; set; }
        public byte TypeContent { get; set; }
        public String TypeContentText { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
