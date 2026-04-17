namespace SunExpert.Security.Domain
{
    public class SecUserSAPCE
    {
        public int UsrID { get; set; }
        public int UssID { get; set; }
        public int UssUserID { get; set; }
        public string UssUserCode { get; set; }
        public string UssPassword { get; set; }
        public string UssDatabase { get; set; }
        public string UssIP { get; set; }
        public string Locked { get; set; }
        public int? UssWorkerID { get; set; }//ID DE EMPLEADO
        public byte UssForceChangePassword { get; set; }
        public byte SecStatus { get; set; }
    }
}
