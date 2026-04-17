namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzConditioningRole
    {
        public int CrlID { get; set; }
        public byte TypeCultive { get; set; }
        public string CrlNameRol { get; set; }
        public decimal CrlMinimunTarget { get; set; }
        public byte TypeUnitMeasurement { get; set; }
        public byte TypeTimeMeasurement { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TypeFreezing { get; set; }
        public byte? TypeLabour { get; set; }
    }
}
