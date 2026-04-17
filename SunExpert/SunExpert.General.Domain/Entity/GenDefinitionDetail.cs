using System;

namespace SunExpert.General.Domain
{
    public partial class GenDefinitionDetail
    {
        public GenDefinitionDetail() { }
        public int DedID { get; set; }
        public int DefID { get; set; }
        public byte DedValue { get; set; }
        public string DedDescription { get; set; }
        public string DedAbbreviation { get; set; }
        //      public string DedObservation { get; set; }
        public string DedFormat { get; set; }
        public string DedHelper { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public string DedHelper2 { get; set; }
        public virtual GenDefinition GenDefinition { get; set; }
    }
}
