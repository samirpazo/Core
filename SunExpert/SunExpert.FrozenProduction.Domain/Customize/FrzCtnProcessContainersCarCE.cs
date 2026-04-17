namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnProcessContainersCarCE
    {
        public int? FasID { get; set; }
        public string FasDescription { get; set; }
        public int NumberBags { get; set; }
        public decimal WeightNetBags { get; set; }
        public decimal? WeightAverageBags { get; set; }
        public string PccDateBegin { get; set; }
        public string HourDateBegin { get; set; }

        public int? FpcID { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public int? PccID { get; set; }
        public string CumNombre { get; set; }
        public string CbdBrans { get; set; }
        public string TypeCutName { get; set; }
        public string FasIDt { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtDescription { get; set; }
        public string TypeCarConditionedName { get; set; }
        public int? TypeCarConditioned { get; set; }
        public int? IncomeTemp { get; set; }
        public int? ExitTemp { get; set; }
    }
}
