using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public class HmnContractReportCE
    {
        public int AmsID { get; set; }
        public int AgtID { get; set; }
        public int? PrsID { get; set; }
        public string AreNameJefatura { get; set; }
        public string AreNameGerencia { get; set; }
        public string PadAddress { get; set; }
        public string PadAddressReference { get; set; }
        public string DedHelperNationality { get; set; }
        public string DedFormatNationality { get; set; }
        public string DedHelperCategory { get; set; }
        public string DedHelperTypeWorker { get; set; }
        public string DedFormatPersonDocument { get; set; }
        public string DedDescriptionDocument { get; set; }
        public string DedHelperTypeTermination { get; set; }
        public string DedHelperTypeHealthRegimen { get; set; }
        public byte? TypePersonDocument { get; set; }
        public int? AgtChildrenQuantity { get; set; }  //Numero de Hijos
        public DateTime? AmsBeginDate { get; set; }
        public DateTime? AmsEndDate { get; set; }
        public DateTime? AmsTerminationDate { get; set; }
        public string AgtSalary { get; set; } // Salario
        public byte? AmsStatus { get; set; }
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
        public int? PrnID { get; set; } // Profecion
        public byte? TypeContract { get; set; } // Tipo de Contrato
        public byte? TypeTermination { get; set; } // Tipo de Cese
        public byte? TypeTurno { get; set; }
        public int? AgtRenovation { get; set; }

        public string AreName { get; set; }
        public string PstName { get; set; }


        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        public DateTime? AmsStartDateMovement { get; set; }
        public DateTime? AmsEndDateMovement { get; set; }


        //CAMPOS DE PAGINACION

        public string PrsDocumentNumber { get; set; }
        public string NtpFullName { get; set; }

        public string DepName { get; set; }
        public string ProName { get; set; }
        public string DisName { get; set; }
    }
}
