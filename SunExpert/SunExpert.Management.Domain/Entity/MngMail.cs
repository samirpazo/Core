namespace SunExpert.Management.Domain
{
    public partial class MngMail
    {
        public MngMail()
        {
            //this.HmnWorkerMail = new HashSet<HmnWorkerMail>();
        }

        public int MacID { get; set; }
        public string MacMail { get; set; }
        public System.DateTime MacDate { get; set; }
        public byte TypeServiceMail { get; set; }
        public byte MacStatus { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }
        //public virtual ICollection<HmnWorkerMail> HmnWorkerMail { get; set; }
    }
}
