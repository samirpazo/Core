using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzDollProccess
    {
        public int DlpID { get; set; }
        public int DlpCorrelative { get; set; }
        public string DlpJuliano { get; set; }
        public string DlpQuantity { get; set; }
        public int VrtID { get; set; }
        public byte TypeCultive { get; set; }
        public byte TypeCrop { get; set; }
        public byte? TypeSend { get; set; }
        public string DlpRow { get; set; }
        public string DlpCol { get; set; }
        public int? CttID { get; set; }
        public byte TypeSelectionFrozen { get; set; }
        public byte TypeFrozenCategory { get; set; }
        public byte SecStatus { get; set; }
        //public DateTime SecCreate { get; set; }
        public int UsrCreateID { get; set; }
        //public DateTime SecUpdate { get; set; }
        public int UsrUpdateID { get; set; }
        public int ClpID { get; set; }
        public List<FrzDollProccessDetail> FrzDollProccessDetails { get; set; }
        public int DlpCodBase { get; set; }
        public string DescripcionIQF { get; set; }
    }
}
