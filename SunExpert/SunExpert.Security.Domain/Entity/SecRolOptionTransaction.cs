namespace SunExpert.Security.Domain
{
    public partial class SecRolOptionTransaction
    {
        public int RotID { get; set; }
        public int RolID { get; set; }
        public int OttID { get; set; }
        public byte SecStatus { get; set; }
    
        public virtual SecOptionTransaction SecOptionTransaction { get; set; }
        public virtual SecRol SecRol { get; set; }
    }
}
