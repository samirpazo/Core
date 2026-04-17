using System.Collections.Generic;

namespace SunExpert.General.Domain
{
    public class GenDefinitionCE
    {
        public int DefID { get; set; }
        public int DedID { get; set; }
        public string DefDescription { get; set; }
        public int DgrID { get; set; }
        public byte SecStatus { get; set; }
        public List<GenDefinitionDetailCE> DefinitionDetails { get; set; }

    }
}
