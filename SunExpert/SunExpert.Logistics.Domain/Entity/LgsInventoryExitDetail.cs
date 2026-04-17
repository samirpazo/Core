using System;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsInventoryExitDetail
    {
        public int IedID { get; set; }
        public int? IexID { get; set; }
        public string IedDescription { get; set; }
        public string ArtCode { get; set; }
        public int? WhsID { get; set; }
        public decimal? IedQuantity { get; set; }
        public byte? TypeCost { get; set; }
        public int? CceID { get; set; }
        public int? BslID { get; set; }
        public string PrjCode { get; set; }
        public string DerDocumentNumber { get; set; }
        public int? DerNumLine { get; set; }
        public int? SitID { get; set; }
        public int? ComID { get; set; }
        public int? SisID { get; set; }
        public byte? TypeMaintenance { get; set; }
        public byte? IedStatus { get; set; }

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual LgsInventoryExit InventoryExit { get; set; }
    }
}
