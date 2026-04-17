using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    // ESTA CLASE FUE CREADA PARA LISTAR EL HISTORIAL DE LOS PERSONA/PRODUCTORES RESPONSABLES DE COBRAR
    // EN LOS FUNDOS - CREADO POR KAREN EL 16/11/2021
    public class TasAgriculturalFarmResponsibleCollectingCE
    {
        public int FrcID { get; set; }  // ID DE LA TABLA HISTORIAL DE RESPONSABLE DE COBRAR
        public int FltID { get; set; }  // FK DE FUNDOS
        public int PrsID { get; set; }  // FK DE PERSONA
        public string FullName { get; set; } // NOMBRE COMPLETO CONCATENADO
        public string PrsDocumentNumber { get; set; } // NUMERO DE DOCUMENTO
        public DateTime? FrcDateBegin { get; set; }  // FECHA QUE INICIÓ COMO RESPONSABLE DE COBRAR
        public DateTime? FrcDateEnd { get; set; }  // FECHA QUE SE LE DIO DE BAJA COMO RESPONSABLE DE COBRAR        
        public byte? FrcStatus { get; set; }

        public byte? TypeSupplier { get; set; }

        public string TypeSupplierText { get; set; }

        //CAMPOS OBLICATORIOS POR AUDITORÍA

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
