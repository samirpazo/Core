namespace SunExpert.QueryManager.Domain.Entity
{
    public class QryConfigurationPermissionUser
    {
        public int CpuID { get; set; }
        public int QryID { get; set; }
        public int OptID { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
