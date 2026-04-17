namespace Sunexpert.FreshProduction.Domain
{
    public class PrfAlbaranQualityCE
    {
        public int CtgID { get; set; }
        public string CtgDescription { get; set; }
        public int QltID { get; set; } //ID De Quality
        public int AlbID { get; set; } //Id de Albaran - Cabecera - Fk
    }
}
