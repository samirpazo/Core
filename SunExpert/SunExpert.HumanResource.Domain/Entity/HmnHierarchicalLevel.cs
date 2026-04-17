namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnHierarchicalLevel
    {
        public int HlvID { get; set; }
        public int OgrID { get; set; }
        public string HlvCode { get; set; }
        public string HlvName { get; set; }
        public string HlvDescription { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
