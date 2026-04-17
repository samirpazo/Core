namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCategoryStateFruitCE
    {
        public int CsfID { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte TypeCategoryFrozen { get; set; }
        public string TypeCategoryFrozenName { get; set; }
        public int FtsID { get; set; }
        public string FtsName { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
