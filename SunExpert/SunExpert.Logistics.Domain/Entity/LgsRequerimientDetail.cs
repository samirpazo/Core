using System;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsRequirementDetail
    {
        public int DerID { get; set; }
        public int? ReqID { get; set; }
        public int? ReqIDPurchase { get; set; }
        public int? DerIDPurchase { get; set; }
        public int? DerNumLine { get; set; }
        public string ArtCode { get; set; }
        public string DerDescription { get; set; }
        public decimal? DerQuantity { get; set; }
        public string UnitMeasurement { get; set; }
        public byte? TypeCurrency { get; set; }
        public decimal? DerAmount { get; set; }
        public string WhsID { get; set; }
        public int? CceID { get; set; }
        public string TypeCost { get; set; }
        public int? BslID { get; set; }
        public string ReqAccount { get; set; }
        public DateTime? ReqDate { get; set; }
        public DateTime? ReqAttentionDate { get; set; }
        public decimal? DerQuantityServed { get; set; }
        public string DerObservation { get; set; }
        public string PrjCode { get; set; }
        public int? SisID { get; set; }
        public string SitName { get; set; }
        public string SisName { get; set; }
        public string ComName { get; set; }
        public int? SitID { get; set; }
        public int? ComID { get; set; }
        public byte? DerStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TypeMaintenance { get; set; }
        public int? PstID { get; set; }
        public byte? TypePriority { get; set; }
        public virtual LgsRequirement Requirement { get; set; }
        public string DerReasonRemoved { get; set; }
    }
}

