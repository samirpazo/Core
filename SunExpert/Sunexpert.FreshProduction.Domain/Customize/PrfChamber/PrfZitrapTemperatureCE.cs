namespace Sunexpert.FreshProduction.Domain
{
    public class PrfZitrapTemperatureCE
    {

        public int TmpID { get; set; }
        public string TmpTemperature01 { get; set; }
        public string TmpTemperature02 { get; set; }
        public string TmpTemperature03 { get; set; }
        public int TmpDiferential { get; set; }
        public int TmpMedia { get; set; }
        public string ChaDescription { get; set; }
        public byte ChaStatus { get; set; }
    }
}
