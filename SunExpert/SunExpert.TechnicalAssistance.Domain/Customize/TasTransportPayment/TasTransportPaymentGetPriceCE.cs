namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPaymentGetPriceCE
    {
        public double cPrice { get; set; }
        public double cPriceAditional { get; set; }
        public double cPriceIGV { get; set; }

        //VARIABLES DE COSTO ESTIMADO
        public double cSolesKG { get; set; }
        public double cDolarKG { get; set; }
    }
}
