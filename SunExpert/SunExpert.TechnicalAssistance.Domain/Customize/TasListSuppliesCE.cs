using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasListSuppliesCE
    {
        public int LsID { get; set; }
        public int? TypeSupplies { get; set; }
        public string LsDescription { get; set; }
        public string DedDescription { get; set; }
        public string LsCode { get; set; }
        public int? PlID { get; set; }
        public string UnitName { get; set; }
        public int? OsID { get; set; }
        public string Cultivo { get; set; }
        public string LsObservation { get; set; }
        public string LsDosisHa { get; set; }
        public string OsDescription { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? SecStatus { get; set; }
        public byte? LsStatus { get; set; }
        public string LsStatusName { get; set; }
        public int? UsrCreateID { get; set; }
        public string CodSenasa { get; set; }
        public string CodPPL { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? DedIDCultivo { get; set; }
        public int? DedIDPlaga { get; set; }
        public int? LsUnitID { get; set; }
        public string Plaga { get; set; }
        public string LsActiveIngredientName { get; set; }

        public int? LsDuration { get; set; }
        public byte? TypeProduct { get; set; }
        public string TypeProductName { get; set; }
        public byte? TypeApplication { get; set; }
        public string TypeApplicationName { get; set; }

        public string LsManufacturer { get; set; }
        public string LsRegisterSenasa { get; set; }
        public string TypeCategory { get; set; }
        public string TypeClassification { get; set; }
        public string LsCas { get; set; }
        public string TypeRainforest { get; set; }
        public string TypeNurture { get; set; }
        public string TypeMorrison { get; set; }
        public string TypePrimafruit { get; set; }
        public string TypeWelamoor { get; set; }
        public string TypeCultipalta { get; set; }
        public string TypeClNk { get; set; }
        public string TypeClCobana { get; set; }
        public string LsReingressTime { get; set; }
    }
}
