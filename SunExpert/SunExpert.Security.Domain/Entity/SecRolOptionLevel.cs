namespace SunExpert.Security.Domain
{
    public partial class SecRolOptionLevel
    {
        public int UolID { get; set; }
        public int RolID { get; set; }
        public int OptID { get; set; }
        public byte TypeLevel { get; set; }
        public System.DateTime UolRegisterDate { get; set; }
        public byte SecStatus { get; set; }
    
        public virtual SecOption SecOption { get; set; }
        public virtual SecRol SecRol { get; set; }
    }
}
