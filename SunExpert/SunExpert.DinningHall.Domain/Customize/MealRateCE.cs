using System;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class MealRateCE
    {
        public int MlrID { get; set; }
        public DateTime MlrValidityDate { get; set; }
        public int MltID { get; set; }
        public int MntID { get; set; }
        public decimal MlrPrice { get; set; }
        public decimal MrlDiscount { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string TypeMenuText { get; set; }
        public string TypeMealText { get; set; }
    }
}
