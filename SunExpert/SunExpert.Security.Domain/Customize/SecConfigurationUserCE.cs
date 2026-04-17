namespace SunExpert.Security.Domain
{
    public class SecUserConfigurationCE
    {
        public int CfgID { get; set; }
        public string CfgDescription { get; set; }
        public byte CfgTheme { get; set; }
        public string CfgToolbar { get; set; }
        public string CfgNavigation { get; set; }
        public int UsrID { get; set; }
        public string UsrName { get; set; }
        public byte SecStatus { get; set; }
    }
}
