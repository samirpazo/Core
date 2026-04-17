namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzConditioningRoleCE
    {
        public int CrlID { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCultiveFormat { get; set; }
        public string CrlNameRol { get; set; }
        public decimal CrlMinimunTarget { get; set; }
        public byte TypeUnitMeasurement { get; set; }
        public byte TypeTimeMeasurement { get; set; }
        public string CrlUnit { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TypeFreezing { get; set; }
        public byte? TypeLabour { get; set; }
        public string TypeFreezingName { get; set; }
        public string TypeLabourName { get; set; }
    }
}
