namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtSealCE
    {
        public int SalID { get; set; }
        public string SalNumber { get; set; }
        public string TypeColorName { get; set; }
        public string TypeColorHexadecimal { get; set; }
        public string TypeSealName { get; set; }
        public int UsrCreateID { get; set; }
        public byte SecStatus { get; set; }




        //Para Paginado
        public byte? TypeColor { get; set; }
        public byte? TypeSeal { get; set; }
    }
}
