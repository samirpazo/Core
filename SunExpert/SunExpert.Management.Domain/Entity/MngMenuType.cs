using System.Collections.Generic;

namespace SunExpert.Management.Domain
{
    public partial class MngMenuType
    {
        public MngMenuType()
        {
            this.MngMealRate = new HashSet<MngMealRate>();
            this.MngMenuDaily = new HashSet<MngMenuDaily>();
        }

        public int MntID { get; set; }
        public string MntName { get; set; }
        public string MntAbbreviature { get; set; }
        public string MntDescription { get; set; }
        public System.DateTime MntValidityDate { get; set; }
        public byte MntStatus { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }

        public virtual ICollection<MngMealRate> MngMealRate { get; set; }
        public virtual ICollection<MngMenuDaily> MngMenuDaily { get; set; }
    }
}
