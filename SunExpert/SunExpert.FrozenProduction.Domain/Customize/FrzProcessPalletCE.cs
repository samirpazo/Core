namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzProcessPalletCE
    {
        public int LlpID { get; set; }
        public int LpsID { get; set; }
        public int RcfID { get; set; }
        public int FagID { get; set; }
        public string FagName { get; set; }
        public byte TypeSelectionFrozen { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public byte TypeFrozenCategory { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public byte TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int VrtID { get; set; }
        public string VrtName { get; set; }
        public int LlpQuantityJaba { get; set; }
    }
}
