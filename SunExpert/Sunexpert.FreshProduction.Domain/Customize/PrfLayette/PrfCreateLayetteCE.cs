using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfCreateLayetteCE
    {


        public int LytID { get; set; }
        public int? LytRow { get; set; }
        public int? LytColumn { get; set; }
        public int? CoolingTime { get; set; }
        public byte? TypeCoolingStatus { get; set; }
        public string TypeCoolingStatusIcon { get; set; }
        public string TypeCoolingStatusColor { get; set; }
        public DateTime? LytDateEnd { get; set; }
        public DateTime? LytDateBegin { get; set; }

        //public int? LayID { get; set; }
        //public int? LpcID { get; set; }
        //public byte? TypeCultive { get; set; }
        //public byte? TypeCrop { get; set; }
        //public int? VrtID { get; set; }
        //public string LayObservation { get; set; }
        //public int? LayRow { get; set; }
        //public int? LayColumn { get; set; }
        //public byte? LayStatus { get; set; }
        //public byte? TypeCoolingStatus { get; set; }
        //public byte? SecStatus { get; set; }
        //public int UsrCreateID { get; set; }
        //public DateTime? SecCreate { get; set; }
        //public int? UsrUpdateID { get; set; }
        //public DateTime? SecUpdate { get; set; }
        //public int? ClbID { get; set; }
        //public string ClbDescription { get; set; }

        ////Para La paginación
        //public int? LppID { get; set; }//Codigo de Tabla
        //public int? LlpID { get; set; }
        //public int? RcfID { get; set; }
        //public int? LppQuantityJaba { get; set; }
        //public byte? TypeCaliber { get; set; }
        //public string  TypeCaliberName { get; set; }
        //public byte? TypeDestiny { get; set; }
        //public string TypeDestinyName { get; set; }
        //public string TypeCultiveName { get; set; }
        //public string VrtIDName { get; set; }
        //public string TypeCropName { get; set; }
        //public int? LlpQuantityJaba { get; set;  }
        //public byte? LayNumberLayette { get; set; }
        //public string LayNumberLayetteText { get; set; }
        //public byte? TypeFrontLayette { get; set; }
        //public string TypeFrontLayetteText { get; set; }
        //public byte? TypeTime { get; set; }
        //public string TypeTimeText { get; set; }
    }
}
