using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingFilter
    {

        public int PltID { get; set; }
        public int UwoOrderProductionID { get; set; }
        public string UwoCustomerID { get; set; }
        public string UwoStatus { get; set; }
        public string OrdAreProduction { get; set; }

        //Paginated
        public DateTime? cDateInitial { get; set; }
        public DateTime? cDateFin { get; set; }
        public byte? cBalance { get; set; }
        public byte? TypePlantProcessing { get; set; }
        public byte? TypeCrop { get; set; }
        public byte? TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public byte? TypeProductionCenter { get; set; }
        public byte? TypeQualityPallet { get; set; }

        public byte? TypeDestiny { get; set; }
        public string TypeProcessingPlant { get; set; }
        public byte? TypeLine { get; set; }

        public int? OrdID { get; set; }
        public int? xPrint { get; set; }
        public byte? TypeCaliber { get; set; }

        public byte? PltState { get; set; }

        public byte? IsRework { get; set; }
        public byte? TypeLineProcess { get; set; }

        public byte? TypeDocPrePac { get; set; }
        public byte? TypeDocSenasa { get; set; }
        public byte? TypeStateShipment { get; set; }
        public byte? TypeBaler { get; set; }

        //public string search { get; set; }
        //public string UwoCustomerName { get; set; }
        //public byte TypeCultive { get; set; }
        //public byte TypeCultiveName { get; set; }
    }
}
