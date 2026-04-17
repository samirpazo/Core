using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.TechnicalAssistance.Domain
{
    // ESTA CLASE FUE CREADA PARA LISTAR EL HISTORIAL DE LAS PERSONAS/SUPERVISOR 
    // EN LOS FUNDOS - CREADO POR KAREN EL 23/11/2021
    public class TasAgriculturalFarmResponsibleSupervisor
    {
        [Key]
        public int FrsID { get; set; }  // ID DE LA TABLA HISTORIAL DEL SUPERVISOR
        public int FagID { get; set; }  // FK DE FUNDO
        public int PrsID { get; set; }  // FK DE PERSONA
        public DateTime? FrsDateBegin { get; set; }  // FECHA QUE INICIÓ COMO SUPERVISOR
        public DateTime? FrsDateEnd { get; set; }  // FECHA QUE SE LE DIO DE BAJA COMO RSUPERVISOR
        public byte? FrsStatus { get; set; }

        //CAMPOS OBLICATORIOS POR AUDITORÍA

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
