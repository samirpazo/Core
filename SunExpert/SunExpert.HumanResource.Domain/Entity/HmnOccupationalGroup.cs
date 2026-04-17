namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnOccupationalGroup
    {
        public int OgrID { get; set; }
        public string OgrCode { get; set; }
        public string OgrName { get; set; }
        public string OgrDescription { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
