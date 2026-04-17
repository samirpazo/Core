using System;
using System.Collections.Generic;

namespace SunExpert.General.Domain
{
    public partial class GenDefinition
    {
        public GenDefinition()
        {
            GenDefinitionDetail = new HashSet<GenDefinitionDetail>();
        }
        public int DefID { get; set; }
        public string DefDescription { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public virtual ICollection<GenDefinitionDetail> GenDefinitionDetail { get; set; }
    }
}
