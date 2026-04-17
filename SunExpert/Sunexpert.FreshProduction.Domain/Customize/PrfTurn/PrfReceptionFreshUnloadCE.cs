using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfReceptionFreshUnloadCE
    {
        public int RftID { get; set; }
        public byte TypeShip { get; set; }
        public string RftPlate { get; set; }
        public int? RcfID { get; set; }
        public int? RftQuantityBoxes { get; set; }
        public int? AtaID { get; set; }
        public string AtaName { get; set; }
        public int? TrnID { get; set; }
        public int? RftQuantityPeople { get; set; }
        public DateTime? RftDateEnd { get; set; }
        public DateTime? RftDateBegin { get; set; }
        public byte? TypeDoorFresh { get; set; }
        public string TypeDoorFreshName { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        //agregados
        public decimal WbbGrossWeight { get; set; }
        public decimal PersonWeight { get; set; }
        public string RcfNumberReferralGuide { get; set; }
        public string RcfNumberHarvestGuide { get; set; }
        public byte? TypeTurn { get; set; }
        public string TypeTurnName { get; set; }
    }
}
