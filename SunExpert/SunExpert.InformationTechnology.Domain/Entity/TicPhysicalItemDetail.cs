namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicPhysicalItemDetail
    {
        public int PidID { get; set; }
        public int PheID { get; set; }
        public int? LcsID { get; set; }
        public int? CptID { get; set; }
        public byte TypePart { get; set; }
        public int? PidAmount { get; set; }
        public byte PidStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }


        public virtual TicPhysicalItem TicPhysicalItem { get; set; }

    }
}
