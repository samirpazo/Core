using System.Collections.Generic;

namespace SunExpert.Management.Domain
{
    public partial class MngMenuDaily
    {
        public MngMenuDaily()
        {
            this.MngMealConsumption = new HashSet<MngMealConsumption>();
            this.MngMenuDailyDetail = new HashSet<MngMenuDailyDetail>();
        }

        public int MndID { get; set; }
        public int MltID { get; set; }
        public int MntID { get; set; }
        public System.DateTime MndDate { get; set; }
        public int MndReserve { get; set; }
        public int MndReserveConfirmate { get; set; }
        public int MndExtra { get; set; }
        public int MndExtraConfirmate { get; set; }
        public int MndUnplanned { get; set; }
        public int MndUnplannedConfirmate { get; set; }
        public byte MndStatus { get; set; }
        public string MndObservation { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }

        public virtual ICollection<MngMealConsumption> MngMealConsumption { get; set; }
        public virtual MngMealType MngMealType { get; set; }
        public virtual MngMenuType MngMenuType { get; set; }
        public virtual ICollection<MngMenuDailyDetail> MngMenuDailyDetail { get; set; }
    }
}
