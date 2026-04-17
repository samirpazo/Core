using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfMaterialReceptionCE
    {
        public int? HvsID { get; set; } // id tabla fundos 
        public DateTime? MarDateHarvestSchedule { get; set; } // fecha de programacion de cosecha 
        public int? MarID { get; set; } // ID tabla  reception materia prima
        public DateTime? MarDateReception { get; set; } // fecha recepcion vigilancia
        public string MarNumberHarvestGuide { get; set; } // numero de guia de cosecha
        public string MarNumberReferralGuide { get; set; } // numero de guia de remision
        public string MarSunshineSeal { get; set; } // presinto sunshine
        public string MarSenasaSeal { get; set; } // presinto senasa
        public byte? TypeProcessingPlant { get; set; } // tipo de procesamiento
        public int? RcsID { get; set; } // id de tabla recepcion vigilancia
        public TimeSpan? MarTimeEntry { get; set; } // hora de entrada 
        public string MarNumberFerralGuideDriver { get; set; } // numero de guia de remision del conductor
        public string MarNumberFerralGuideMaterials { get; set; } // numero de guia de remision de materiales
        public string MarNumberFerralGuideDriverMaterials { get; set; } //numero de guia de remision del conductor de materiales
        public byte? TypeBaler { get; set; } // tipo de empacadora (maquila u otra)
        public int? MarHarvestedCotsQuantity { get; set; } // cantidad de cunas cosechadas
        public byte? TypeService { get; set; } // tipo de servicio
        public byte? TypeOrigin { get; set; } // tipo de origen 
        public byte? TypeCultive { get; set; } // tipo de cultivo
        public byte? TypeDestiny { get; set; } // destino
        public byte? TypeCrop { get; set; }
        public int? PrdID { get; set; }
        public int? FagID { get; set; }
        public string FagName { get; set; }
        public string PrdCardName { get; set; } // Nombre del productor 
        public int? FltID { get; set; }
        public string FltName { get; set; }
        public int? VrtID { get; set; }
        public byte? MarState { get; set; } // determina si el registro ha sido actualizado para mostrar el registro desde mi tabla
        public byte? MarAddHeavy { get; set; } // estado de agregado al pesado
        public string MarObservations { get; set; } // observaciones de mi tabla

        // data para ser mapeada con el filter 

        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }

        //public byte? TypeState { get; set; } // para filtrar por el estado


        //CAMPOS EDGAR
        public string TypeCropName { get; set; }

        public string VrtDescription { get; set; }
        // public Byte? TypeCrop { get; set; }
        // public string TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        //public string TypeCultiveName { get; set; }
        public int? AmountJabasWeigh { get; set; }
        public double? WbbGrossWeight { get; set; }
        public double? WbbNetWeight { get; set; }
        public int? TcID { get; set; }
        public string TcDescription { get; set; }
        public int? LprID { get; set; }

    }
}
