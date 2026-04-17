using System;

namespace SunExpert.General.Domain
{
    public partial class GenDefinitionGroup
    {
        public GenDefinitionGroup()
        {
            //this.GenDefinitionGroupDetail = new HashSet<GenDefinitionGroupDetail>();
        }

        public int DgrID { get; set; }
        public string DgrDescription { get; set; }
        public int? DefID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        //public virtual ICollection<GenDefinitionGroupDetail> GenDefinitionGroupDetail { get; set; }
    }
}
