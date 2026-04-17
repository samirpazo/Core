using System.Collections.Generic;

namespace SunExpert.Management.Domain
{
    public partial class MngMealType
    {
        public MngMealType()
        {
            this.MngMealRate = new HashSet<MngMealRate>();
            this.MngMealTypeDetail = new HashSet<MngMealTypeDetail>();
            this.MngMenuDaily = new HashSet<MngMenuDaily>();
        }

        public int MltID { get; set; }
        public byte TypeMeal { get; set; }
        public decimal MltPriceDefault { get; set; }
        public decimal MltDiscountDefault { get; set; }
        public System.DateTime MltBeginHour { get; set; }
        public System.DateTime MltEndHour { get; set; }
        public byte SecStatus { get; set; }

        public virtual ICollection<MngMealRate> MngMealRate { get; set; }
        public virtual ICollection<MngMealTypeDetail> MngMealTypeDetail { get; set; }
        public virtual ICollection<MngMenuDaily> MngMenuDaily { get; set; }
    }
}
