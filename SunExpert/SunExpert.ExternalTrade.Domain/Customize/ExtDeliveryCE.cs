using System;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtDeliveryCE
    {
        public string DATE { get; set; }
        public string CUSTOMER { get; set; }
        public string COMMODITY { get; set; }
        public string VARIETY { get; set; }
        public string MARK { get; set; }
        public string BOOKING { get; set; }
        public string SHIPPING_LINE { get; set; }
        public string VESSEL_VOYAGE { get; set; }
        public string POD { get; set; }
        public string ETD { get; set; }
        public string ETA { get; set; }
        public string CONTAINER_N { get; set; }
        public int QUANTITY { get; set; }
        public decimal NET_WEIGHT { get; set; }
        public decimal GROSS_WEIGHT { get; set; }
        public string TEMPERATURE { get; set; }
        public string TERMOREGISTER_N { get; set; }
        public string CUSTOMS_SEAL { get; set; }
        public string SHIPPING_LINE_SEAL { get; set; }
        public string SENASA_APHIS_SEAL { get; set; }
        public string SUNSHINE_SEALS { get; set; }
        public string STICKERS { get; set; }
        public string U_SUN_TERMO1 { get; set; }
        public string U_SUN_TERMO2 { get; set; }
        public string U_SUN_BRAND1 { get; set; }
        public string U_SUN_BRAND2 { get; set; }
        public string U_SUN_PALLET1 { get; set; }
        public string U_SUN_PALLET2 { get; set; }
        public short? U_SYP_FILTROS { get; set; }
        public string HUMIDITY { get; set; }
        public string VENTILATION { get; set; }
        public string ATMOSPHERE { get; set; }
        public string OXYGEN { get; set; }
        public string DIOXIDE { get; set; }
        public string DOCNUM { get; set; }
        public int DocEntry { get; set; }
        public int? DocEntryDelivered { get; set; }
        public string PEDIDOIQF { get; set; }
        public string U_SYP_AREAPROD { get; set; }

    }
}
