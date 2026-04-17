using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzDollTable
    {
        [Key]
        public int DtbID { get; set; }
        public int DlpID { get; set; }
        public int DlpQuantity { get; set; }
        public int CttID { get; set; }
        public byte IsTransfer { get; set; }
        public int DlpIDTransfer { get; set; }
        public int CttIDTransfer { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public int? ClpIDX { get; set; }
        public int? ClpIDOrigin { get; set; }
        public int? DlpCodBase { get; set; }
    }
}
