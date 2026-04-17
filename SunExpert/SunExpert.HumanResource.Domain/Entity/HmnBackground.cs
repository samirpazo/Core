using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnBackground
    {
        public HmnBackground()
        {
            this.HmnBackgroundDetail = new HashSet<HmnBackgroundDetail>();
        }
        public int BgrID { get; set; }
        public int WkrID { get; set; }
        public int CtrID { get; set; }
        public int UsrID { get; set; }
        public int PstUserID { get; set; }
        public byte TypeQualification { get; set; }
        public decimal BrgQualification { get; set; }
        public int BgrStatus { get; set; }
        public string BgrObservation { get; set; }
        public System.DateTime BgrDate { get; set; }
        public byte SecStatus { get; set; }
        public virtual ICollection<HmnBackgroundDetail> HmnBackgroundDetail { get; set; }
        //public virtual SecUser SecUser { get; set; }
    }
}
