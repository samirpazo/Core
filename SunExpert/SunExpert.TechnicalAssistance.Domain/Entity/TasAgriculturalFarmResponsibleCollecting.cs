using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.TechnicalAssistance.Domain
{
    // ESTA CLASE FUE CREADA PARA LISTAR EL HISTORIAL DE LAS PERSONAS/PRODUCTORES RESPONSABLES DE COBRAR
    // EN LOS FUNDOS - CREADO POR KAREN EL 16/11/2021
    public class TasAgriculturalFarmResponsibleCollecting
    {
        [Key]
        public int FrcID { get; set; }  // ID DE LA TABLA HISTORIAL DE RESPONSABLE DE COBRAR
        public int FltID { get; set; }  // FK DE LOTE
        public int PrsID { get; set; }  // FK DE PERSONA
        public int PrdID { get; set; }  // 
        public byte? TypeSupplier { get; set; }  // TIPO DE PROVEDOR
        public DateTime? FrcDateBegin { get; set; }  // FECHA QUE INICIÓ COMO RESPONSABLE DE COBRAR
        public DateTime? FrcDateEnd { get; set; }  // FECHA QUE SE LE DIO DE BAJA COMO RESPONSABLE DE COBRAR
        public byte? FrcStatus { get; set; }

        //CAMPOS OBLICATORIOS POR AUDITORÍA

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
