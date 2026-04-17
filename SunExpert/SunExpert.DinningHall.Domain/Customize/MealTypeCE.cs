using System;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class MealTypeCE
    {
        public int MltID { get; set; }
        public string TypeMealText { get; set; }
        public byte? TypeMeal { get; set; }
        public decimal MltPriceDefault { get; set; }
        public decimal MltDiscountDefault { get; set; }
        public DateTime MltBeginHour { get; set; }
        public DateTime MltEndHour { get; set; }
        public byte SecStatus { get; set; }
        public byte? MltBeforeHoursCancel { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
