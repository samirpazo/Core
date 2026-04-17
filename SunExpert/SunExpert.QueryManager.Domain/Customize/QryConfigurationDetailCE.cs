namespace SunExpert.QueryManager.Domain.Customize
{
    public class QryConfigurationDetailCE
    {
        public int CfdID { get; set; }
        public int QryID { get; set; }
        public byte TypeParameter { get; set; }
        public string TypeParameterName { get; set; }
        public string TypeParameterHelper { get; set; }
        public string TypeParameterAbbreviation { get; set; }
        public string CfdParameterName { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public int? CfdPosition { get; set; }
        public int? CfdDefID { get; set; }

        public string CfdItemValue { get; set; }
        public string CfdItemText { get; set; }
        public string CfdQuerySql { get; set; }
    }
}
