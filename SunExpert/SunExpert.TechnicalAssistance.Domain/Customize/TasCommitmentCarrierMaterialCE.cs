namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasCommitmentCarrierMaterialCE
    {
        public int CcmID { get; set; }
        public string CcmCode { get; set; }
        public int DrvID { get; set; }
        public string ArtID { get; set; }
        public int CcmCount { get; set; }
        public int CcmDebit { get; set; }
        public byte CcmReturnStatus { get; set; }
        public int CcmCampaignNumber { get; set; }
        public int CcmStatus { get; set; }
        public int SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public int SecUpdate { get; set; }
        public string DriverName { get; set; }
        public string DocumentNumber { get; set; }
        public string ArticleName { get; set; }
        public int DownloadTemplate { get; set; }
        public string CcmDocumentName { get; set; }
        public string campaign { get; set; }

        public string material { get; set; }
        public string driver { get; set; }
        //public string documentNumber { get; set; }
        public string cantidad { get; set; }
        public string fecha { get; set; }
        public string para { get; set; }
        public string position { get; set; }
        public string company { get; set; }
    }
}
