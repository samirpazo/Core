using System;
using System.Collections.Generic;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtSaleOrderCE
    {

        public int DocEntry { get; set; }
        public int DocNum { get; set; }
        public string SorRucClient { get; set; }
        public string SorBusinessName { get; set; }
        public string SorPointArrivalAdress { get; set; }
        public string SorBrandVehicle { get; set; }
        public string SorVehicle { get; set; }
        public string SorPlateVehicle { get; set; }
        public string SorDriverLicense { get; set; }
        public string SorDriverName { get; set; }
        public string SorBusinessNameTransport { get; set; }
        public string SorRucTransport { get; set; }
        public string SorNumberBooking { get; set; }
        public string SorNumberContainer { get; set; }
        public string SorCustomerName { get; set; }
        public decimal? SorWeightNet { get; set; }
        public decimal? SorWeightGross { get; set; }
        public string SorConstancyInscription { get; set; }
        public string SorComments { get; set; }
        public string SorDriverShortName { get; set; }
        public string SorDriverLastName { get; set; }
        public string SorDam { get; set; }
        public decimal? SorQuantityBox { get; set; }
        public string SorSealAduana { get; set; }
        public string SorDirDispach { get; set; }
        public string DptIDStartPoint { get; set; }
        public string PrvIDStartPoint { get; set; }
        public string DtrIDStartPoint { get; set; }
        public string DptIDArrivalPoint { get; set; }
        public string PrvIDArrivalPoint { get; set; }
        public string DtrIDArrivalPoint { get; set; }
        public string DptIDStartPointName { get; set; }
        public string PrvIDStartPointName { get; set; }
        public string DtrIDStartPointName { get; set; }
        public string DptIDArrivalPointName { get; set; }
        public string PrvIDArrivalPointName { get; set; }
        public string DtrIDArrivalPointName { get; set; }
        public string RegStablishmentCodeArrival { get; set; }



        public virtual List<ExtSaleOrderDetailCE> ExtSaleOrderDetails { get; set; }
    }
}
