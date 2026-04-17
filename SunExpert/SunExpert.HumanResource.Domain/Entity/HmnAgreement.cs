using System;
using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.Framework.Encrypt;

namespace SunExpert.HumanResource.Domain
{
    public class HmnAgreement
    {
        public int AgtID { get; set; }
        public int? AgtChildrenQuantity { get; set; }  //Numero de Hijos
        public DateTime? AgtBeginDate { get; set; }
        public DateTime? AgtEndDate { get; set; }
        public DateTime? AgtTerminationDate { get; set; }
        public int? AgtMaximunDay { get; set; } // Jornada maxima

        public string AgtServiceDescription { get; set; }
        public byte? AgtMonthsProbation { get; set; }

        private string _agtSalary;        
        public string AgtSalary
        {
            get; set;
            //get => Encrypter.Decrypt(_agtSalary);
            //set => _agtSalary = Encrypter.Encrypt(value);
        } // Salario
        public DateTime? AgtAdmissionDate { get; set; } 
        public byte? AgtStatus { get; set; }
        public int WkrID { get; set; } // ID del Trabajador
        public byte? TypePayroll { get; set; } //Planilla
        public int? AreID { get; set; } //Area
        public int? CceID { get; set; } //Centro de Costo
        public byte? TypeCategory { get; set; } //Categoria
        public int? CmpID { get; set; } // Campaña
        public int? GngID { get; set; } //Cuadrilla
        public int? BslID { get; set; } //Linea de Negocio
        public byte? TypeSituation { get; set; } //Tipo de Situacion -Costo Fijo o Variable
        public byte? TypeSpecialSituation { get; set; } // Situacion Especial
        public byte? TypeCivilStatus { get; set; } // Estado Civil
        public byte? TypeWorker { get; set; } // Tipo de Trabajador
        public byte? TypeLaborRegime { get; set; } // Regimen laboral
        public byte? TypeOccupationalCategory { get; set; } //Cat. Ocupacional
        public int? LveID { get; set; } // Id Education Level
        public int? PstID { get; set; } // Posicion
        public int? PrnID { get; set; } // Profesion
        public byte? TypeContract { get; set; } // Tipo de Contrato
        public byte? TypeTermination { get; set; } // Tipo de Cese
        public byte? TypeTurno { get; set; }
        public int? AgtRenovation { get; set; }
        public int? RqpID { get; set; } // ID de Requerimiento de Personal
        //public int? AmsID { get; set; }        
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual HmnWorkert HmnWorkert { get; set; }
        public virtual ICollection<HmnAgreementMovemts> AgreementMovemts { get; set; }
    }
}
