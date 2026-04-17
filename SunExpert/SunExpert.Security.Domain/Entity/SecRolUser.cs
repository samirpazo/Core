namespace SunExpert.Security.Domain
{
     
    public partial class SecRolUser
    {
        public int RusID { get; set; }
        public int RolID { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
    
        public virtual SecRol SecRol { get; set; }
        public virtual SecUser SecUser { get; set; }
    }
}
