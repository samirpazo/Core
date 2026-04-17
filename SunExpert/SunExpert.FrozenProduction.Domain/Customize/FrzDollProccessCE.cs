
using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzDollProccessCE
    {
        public int DlpID { get; set; }
        public int? DlpCorrelative { get; set; }
        public string DlpJuliano { get; set; }
        public int? DlpQuantity { get; set; }
        public int? VrtID { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCrop { get; set; }
        public byte? DlpState { get; set; }
        public byte? TypeSend { get; set; }
        public string DlpRow { get; set; }
        public string DlpCol { get; set; }
        public byte? SecStatus { get; set; }

        public byte? TypeSelectionFrozen { get; set; }
        public byte? TypeFrozenCategory { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }


        public string VrtName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeSendName { get; set; }
        public string DlpPosition { get; set; }

        public int? CttID { get; set; }

        public string TypeFrozenCategoryName { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public string NPallet { get; set; }
        public int? RcfID { get; set; }

        public decimal? AverageWeightJabaN { get; set; }
        public int? DlpCodBase { get; set; }
        public int? DtbID { get; set; }

        public int? TrnID { get; set; }
        public int? DlpTypeDiscard { get; set; }
        public int? DlpStatusObservation { get; set; }
        public int? LncID { get; set; }
        public int? ClpID { get; set; }
        public byte? DeleteRow { get; set; }
    }
}
