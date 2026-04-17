using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnGenerateTxtCE
    {
        public int AgtID { get; set; }
        public int? AgtChildrenQuantity { get; set; }  //Numero de Hijos
        public DateTime? AgtBeginDate { get; set; }
        public DateTime? AgtEndDate { get; set; }
        public DateTime? AgtTerminationDate { get; set; }
        public int? AgtMaximunDay { get; set; } // Jornada maxima
        public string AgtSalary { get; set; } // Salario
        public DateTime AgtAdmissionDate { get; set; }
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
        public int? PrnID { get; set; } // Profecion
        public byte? TypeContract { get; set; } // Tipo de Contrato
        public byte? TypeTermination { get; set; } // Tipo de Cese
        public byte? TypeTurno { get; set; }
        public int? AgtRenovation { get; set; }
        public int? RqpID { get; set; } // ID de Requerimiento de Personal

        public string AreName { get; set; }
        public string CceName { get; set; }
        public string PstName { get; set; }


        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual HmnWorkertCE WorkertCE { get; set; }
        public List<HmnAgreementMovemtsCE> AgreementMovemtsCE { get; set; }


        //CAMPOS DE PAGINACION

        public string PrsDocumentNumber { get; set; }
        public string NtpFullName { get; set; }
        public DateTime? NtpBirthDate { get; set; }
        public string PadAddress { get; set; }
        public string PadAddressReference { get; set; }
        public string DepName { get; set; }
        public string ProName { get; set; }
        public string DisName { get; set; }
        public string Search { get; set; }
        public string BatAccountNumber { get; set; }
        public string CodEntityBank { get; set; }
        public string CodDocument { get; set; }
        public string NtpName { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public byte? TypeSexName { get; set; }
        public string CodNational { get; set; }
        public string PpnNumberPhoneName { get; set; }
        public string PemEmailName { get; set; }
        public string PadCodeUbigeo { get; set; }
        public string CodTypeRegime { get; set; }
        public string CodTypeInsurance { get; set; }
        public string CodTypePension { get; set; }
        public string CodTypeRegimeLabor { get; set; }
        public string CodEducationSituation { get; set; }
        public int? CodSunatOccupation { get; set; }
        public string CodCUSPP { get; set; }
        public string CodTypeContrat { get; set; }
        public string CodTypeTurn { get; set; }
        public string CodTypeRemuneration { get; set; }
        public byte? SituationWorker { get; set; }
        public string CodTypeWorker { get; set; }
        public byte? CodDisability { get; set; }
        public string CodTypeCategoryWorker { get; set; }
        public string CodCountry { get; set; }

    }
}
