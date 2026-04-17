using System;

namespace SunExpert.ExternalTrade.Domain.Entity
{
    public class ExtShipmentNotifier
    {
        public int EsnID { get; set; }
        public int EspID { get; set; }
        public string EsnNotifyBusinessName { get; set; }
        public string EsnNotifyAddress { get; set; }
        public string EsnTelfNumber { get; set; }
        public string EsnFax { get; set; }
        public string EsnVatTax { get; set; }
        public string EsnContac { get; set; }
        public string EsnEmail { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        // datos de shipment (cabecera)
        public virtual ExtShipment ExtShipmentData { get; set; }
    }
}
