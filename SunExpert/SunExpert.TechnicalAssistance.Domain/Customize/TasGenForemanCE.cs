namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasGenForemanCE
    {
        public int HvsID { get; set; }
        public int? GenForemanID { get; set; }
        public int? GfrID { get; set; }
        public int? NtpIDDriver { get; set; }
        public string DriverName { get; set; }
        public string VehPlate { get; set; }
        public int? HvsQuantityPerson { get; set; }
        public int? HvsQuantityMaterial { get; set; }
        public int? NtpSuperviceID { get; set; }
        public string FltCodSenasa { get; set; }
        public string Worker { get; set; }
        public int? FltID { get; set; }
        public string FltName { get; set; }
        public int? PrdID { get; set; }
        public string PrdText { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropText { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveText { get; set; }
        public int? VrtID { get; set; }
        public string VrtDescription { get; set; }
        public int? ZonID { get; set; }
        public string ZonDescription { get; set; }
        public int? SzoID { get; set; }
        public string SzoDescription { get; set; }
        public string Supervice { get; set; }

        public int? NtpIDDriverSecondary { get; set; }
        public string DriverNameSecondary { get; set; }
        public string VehPlateSecondary { get; set; }
    }
}
