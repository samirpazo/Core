namespace SunExpert.Ptar.Domain.Entity
{
    public class PtrKardex
    {
        public int KrdID { get; set; }
        public byte TypeDocument { get; set; }
        public decimal Quantity { get; set; }
        public string UnitMeasure { get; set; }
        public string CodeSap { get; set; }
    }
}
