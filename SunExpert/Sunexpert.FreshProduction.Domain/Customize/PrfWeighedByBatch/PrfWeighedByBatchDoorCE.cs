namespace Sunexpert.FreshProduction.Domain
{
    public class PrfWeighedByBatchDoorCE
    {

        public int WpbID { get; set; }
        public int? RcfID { get; set; }
        public int? RcfGngID { get; set; }
        public byte? WpbInProcess { get; set; }
        public string RcfNumberHarvestGuide { get; set; }
        public byte? TypeDoor { get; set; }



        //Adicionales
        public string TypeDoorName { get; set; }
        public int? inProcess { get; set; }
    }
}
