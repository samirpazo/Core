using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfAlbaranSapLotCE
    {
        public int RcfID { get; set; }
        public string RcfCode { get; set; }
        public int AlsID { get; set; }
        public int AlbID { get; set; }
        public int FltID { get; set; }
        //public string FltName { get; set; } // Nombre de Lote
        public int FagID { get; set; }
        public string FagName { get; set; }
        public string PrdCardName { get; set; }
        public string PrdCardNameResponsable { get; set; }
        public string FltName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; } //Nombre Cultivo, Mango, Palto
        public string TypeCultiveHelper { get; set; } //Nombre Cultivo, Mango, Palto
        public byte TypeCrop { get; set; }
        public string TypeCropName { get; set; } // Tipo de Cultivo - Organico
        public string TypeCropHelper { get; set; } // Tipo de Cultivo - Organico
        public int VrtID { get; set; }
        public string VrtName { get; set; } // Nombre de Variedad
        public string VrtHelper { get; set; } // Nombre de Variedad
        public byte? TypeProcessingPlant { get; set; }
        public string TypeProcessingPlantName { get; set; } // Nombre de Planta Procesadora
        public byte? TypeBaler { get; set; }
        public string TypeBalerName { get; set; } // Nombre de Empacadora
        public byte? AlsStatusSap { get; set; }
        public string AlbStatusSapName { get; set; }
        public int AmountJabasWeigh { get; set; }
        public string TypeAlertName { get; set; }
        public string TypeAlertColor { get; set; }
        public byte? SecStatus { get; set; }


        //Param de Peso Promedio
        public decimal? WpcMin { get; set; }
        public decimal? WpcMax { get; set; }

        //Existe Lote descartes
        public int? LdhDiscardDamage { get; set; }
        public decimal? LdhDiscartTotal { get; set; }
        public decimal? LdhWeightExportable { get; set; }
        public decimal? LdhDiscartTotalPerce { get; set; }
        public int? LdhQuantityJaba { get; set; }
        public decimal? LppWeightCalibrated { get; set; }

        //nuevos
        public string RcfNumberReferralGuide { get; set; }
        public string RcfNumberHarvestGuide { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string PrdCardCode { get; set; }
        public string PrdCardCodeResponsable { get; set; }
        public string ZonName { get; set; }
        public byte AlbIgv { get; set; }

        public decimal? RcfWeightGuide { get; set; } // Peso Guia

        public decimal? RcfWeightTicket { get; set; } // Peso Ticket

        public decimal? WbbNetWeight { get; set; } // Peso Planta

        public byte? TypeWeight { get; set; } //Tipo de Pago

        public string TypeNegociationName { get; set; }
        public DateTime? RcfDateReception { get; set; }
        public int? ExistPrice { get; set; }
    }
}
