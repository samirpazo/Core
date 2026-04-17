namespace SunExpert.QueryManager.Domain.Entity
{
    public class QryConfiguration
    {
        public int QryID { get; set; }
        public int OptID { get; set; }
        public string QryNameSp { get; set; }
        public string QryNameReport { get; set; }
        public bool? QryViewTitleExcel { get; set; }
        public bool? QryViewSubtitleExcel { get; set; }
        public int? QryViewBorderExcel { get; set; }
        public string QryBgHeader { get; set; }
        public string QryColorHeader { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public string QryDatabaseName { get; set; }
        //public string QryDateBeginNameParam { get; set; }
        //public string QryDateEndNameParam { get; set; }

        public string QryParamsArray { get; set; }
    }
}
