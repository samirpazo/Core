using System;

namespace SunExpert.General.Domain
{
    public partial class GenDefinitionGroupDetail
    {
        public int DgdID { get; set; }
        public int DgrID { get; set; }
        public int DedID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

        //public virtual GenDefinitionDetail GenDefinitionDetail { get; set; }
        //public virtual GenDefinitionGroup GenDefinitionGroup { get; set; }
    }
}
