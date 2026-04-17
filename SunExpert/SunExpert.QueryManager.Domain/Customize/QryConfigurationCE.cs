namespace SunExpert.QueryManager.Domain.Customize
{
    public class QryConfigurationCE
    {
        public int QryID { get; set; }
        public int OptID { get; set; }
        public string OptName { get; set; }
        public string QryNameSp { get; set; }
        public string QryNameReport { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string QryDatabaseName { get; set; }
        public string QryDatabaseNameName { get; set; }


        //aaaa
        //public DateTime? DateBegin { get; set; }
        //public DateTime? DateEnd { get; set; }
        //public string QryDateBeginNameParam { get; set; }
        //public string QryDateEndNameParam { get; set; }

        public string QryNameProcedure { get; set; }
        public string QryParamsArrayValue { get; set; }
        public string QryParamsArray { get; set; }
        public int QryViewTitleExcel { get; set; }
        public int QryViewSubtitleExcel { get; set; }
        public int QryViewBorderExcel { get; set; }
        public string QryBgHeader { get; set; }
        public string QryColorHeader { get; set; }

        //FILTER
        public int UsrID { get; set; }
        public string Search { get; set; }
    }
}
