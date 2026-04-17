using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasConfigurationPriceTransportCE
    {
        public int TcpID { get; set; } //PK
        public int LocaleID { get; set; }
        public int? ZonID { get; set; }
        public byte TypeTransport { get; set; }
        public string TypeCalculate { get; set; }
        public int? TypeVehicle { get; set; }
        public byte? TypeCultive { get; set; }
        public int? Km { get; set; }
        public int? Capacity { get; set; }
        public decimal Price { get; set; }
        public decimal PriceAditional { get; set; }
        public byte? IsOldPrice { get; set; }
        public string Empaca { get; set; }
        public string Code { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public string LocaleName { get; set; }
        public string ZoneName { get; set; }
        public string TypeTransportName { get; set; }
        public string TypeVehicleName { get; set; }
        public string TypeCultiveName { get; set; }
        public virtual List<TasTransportPriceRate> ConfigurationPriceRate { get; set; }
    }
}
