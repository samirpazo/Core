namespace Sunexpert.FreshProduction.Domain
{
    public class SlsBoarningScheduleDetail
    {
        public int DbsID { get; set; }
        public int BosID { get; set; }
        public string ArtCode { get; set; }     // CODIGO DEL PRODUCTO TERMINADO
        public string ArtDescription { get; set; }      // DESCRIPCION DEL PRODUCTO TERMINADO
        public string Presentation { get; set; }
        public string Caliber { get; set; }
        public decimal? BosPalletBoxs { get; set; }
        public decimal? BosKilosPresentation { get; set; }
        public decimal? Quantity { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCrop { get; set; }
        public int VrtID { get; set; }

        public byte? DbsStatus { get; set; }
        public int SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public int SecUpdate { get; set; }
        public virtual SlsBoardingSchedule SlsBoardingSchedule { get; set; }
    }
}
