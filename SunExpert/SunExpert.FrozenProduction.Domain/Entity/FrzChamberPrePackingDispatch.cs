using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberPrePackingDispatch
    {
        public int PppID { get; set; }
        public int CppID { get; set; }
        public DateTime SecCreate { get; set; }
        public int SecStatus { get; set; }
        public DateTime DateLoading { get; set; }
        public string NumberContainer { get; set; }
        public string CumName { get; set; }
        public int NumberBox { get; set; }
        public string NumberPurchase { get; set; }
        public decimal WeightNet { get; set; }
        public string ProductDescription { get; set; }
        public decimal WeightGross { get; set; }
        public string VrtName { get; set; }
        public int Temperature { get; set; }
        public string Presentation { get; set; }
        public string CustomsSeal { get; set; }
        public string FormatString { get; set; }
        public string ShippingSeal { get; set; }
        public string Booking { get; set; }
        public string SealSunshine { get; set; }
        public string Ship { get; set; }
        public string Stickers { get; set; }
        public string ShippingCompany { get; set; }
        public string OthersStickers { get; set; }
        public string DestinationPort { get; set; }
        public string NumberThermoregistration { get; set; }
        public int CumID { get; set; }
        public int VrtID { get; set; }
        public string Observations { get; set; }

    }
}
