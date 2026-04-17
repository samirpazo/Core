using System;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnOrganizationLevel
    {
        public HmnOrganizationLevel()
        {
            //  this.GenPositionChild = new HashSet<GenPosition>();
        }
        public int OrgID { get; set; }
        public int PstID { get; set; }
        public Nullable<int> PstParentID { get; set; }
        public Nullable<byte> OrgIsAsistent { get; set; }
        public Nullable<byte> OrgJump { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        //   public virtual ICollection<GenPosition> GenPositionChild { get; set; }
        //  public virtual GenPosition GenPositionParent { get; set; }
    }
}
