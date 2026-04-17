using System;
using System.Collections.Generic;

namespace SunExpert.Logistics.Domain
{
    public class LgsRequirementDetailCE
    {
        public int? DerID { get; set; }
        public int? ReqID { get; set; }
        public string ReqDocumentNumber { get; set; }
        public int? DerNumLine { get; set; }
        public string ArtCode { get; set; }
        public string DerDescription { get; set; }
        public decimal? DerQuantity { get; set; }
        public string UnitMeasurement { get; set; }
        public byte? TypeCurrency { get; set; }
        public decimal? DerAmount { get; set; }
        public string WhsID { get; set; }
        public int? CceID { get; set; }
        public byte? TypeCost { get; set; }
        public int? BslID { get; set; }
        public string ReqAccount { get; set; }
        public DateTime? ReqDate { get; set; }
        public DateTime? ReqAttentionDate { get; set; }
        public DateTime? ReqAuthorizationDate { get; set; }
        public decimal? DerQuantityServed { get; set; }
        public string DerObservation { get; set; }
        public string PrjCode { get; set; }
        public int? SisID { get; set; }
        public int? SitID { get; set; }
        public int? ComID { get; set; }
        public byte? TypeMaintenance { get; set; }
        public byte? TypePriority { get; set; }
        public string TypePriorityName { get; set; }
        public byte? DerStatus { get; set; }
        public string DerStatusName { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public int? OrdID { get; set; }
        public DateTime? OrdDate { get; set; }
        public string TypeMaintenanceName { get; set; }
        public byte? TypeRequirement { get; set; }
        public int? AreID { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? ItmsGrpCod { get; set; }
        public int? ItemsCod { get; set; }
        public string CceName { get; set; }
        public string CceCode { get; set; }
        public string BslName { get; set; }
        public string SitName { get; set; }
        public string ComName { get; set; }
        public string SisName { get; set; }
        public string BslCode { get; set; }
        public string PrjName { get; set; }
        public string TypeCostName { get; set; }
        public string DerDocumentNumber { get; set; }
        public string AcoName { get; set; }
        public string AcoID { get; set; }
        public string UsrName { get; set; }
        //ORDER
        public string DocNumOutput { get; set; }

        public string Location1 { get; set; }
        public string Location2 { get; set; }

        public decimal? LastPurPrc { get; set; }
        public decimal? OnHand { get; set; }
        public string LastPurCur { get; set; }

        public string ConName { get; set; }

        public int? DerUsrRemoved { get; set; }
        public string DerUsrRemovedName { get; set; }
        public string GroupAccount { get; set; }
        public DateTime? DerDayRemoved { get; set; }
        public string DerCodeSeal { get; set; }
        public int? DocNumSap { get; set; } //Leyner
        public virtual List<string> SealCodes { get; set; }
    }
}
