using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfProcessLayetteCE
    {
        public int PlyID { get; set; }
        public string PlyNumberProcess { get; set; }
        public byte TypeTank { get; set; }
        public byte PlyPositionTank { get; set; }
        public byte TypeNumberLayette { get; set; }
        public byte TypeFrontLayette { get; set; }
        public byte TypeTimeHydrothermal { get; set; }
        public byte TypeQuality { get; set; }
        public string PlyNumberTreatment { get; set; }
        public DateTime PlyTimeBegin { get; set; }
        public DateTime PlyTimeEnd { get; set; }

        public byte TypeLineProcess { get; set; }
        public byte TypeDestiny { get; set; }
        public byte PlyStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        //Para Paginado descripciones 
        public string TypeTankName { get; set; }
        public string TypeNumberLayetteName { get; set; }
        public string TypeFrontLayetteName { get; set; }
        public string TypeTimeHydrothermalName { get; set; }
        public string TypeQualityName { get; set; }
        public string TypeLineProcessName { get; set; }
        public string TypeDestinyName { get; set; }
        public int LlpQuantityJaba { get; set; }
    }
}
