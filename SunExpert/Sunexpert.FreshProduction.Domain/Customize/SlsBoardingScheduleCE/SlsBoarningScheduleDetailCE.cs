namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class SlsBoarningScheduleDetailCE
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
        public string TypeCultiveText { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropText { get; set; }
        public int? VrtID { get; set; }
        public string VrtDescription { get; set; }


        public virtual SlsBoarningScheduleCE SlsBoarningSchedule { get; set; }
    }
}
