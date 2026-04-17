using System;
using System.Collections.Generic;
using SunExpert.General.Domain.Customize;

namespace SunExpert.General.Domain
{
    public class GenPersonCE
    {
        public int? PrsID { get; set; }
        public int? ID { get; set; }//.dsds
        public string PrsDocumentNumber { get; set; }
        public string NtpFullName
        {
            get { return NtpPaternalSurname + " " + NtpMaternalSurname + " " + NtpName; }
        }
        public string PrsFullName { get; set; }
        public string PstName { get; set; }
        public string PrsAddress { get; set; }
        public int? NatID { get; set; }
        public int? AreID { get; set; }
        public string AreName { get; set; }
        public DateTime? CtrEndDate { get; set; }
        public DateTime? CtrBeginDate { get; set; }
        public DateTime? CtrAdmissionDate { get; set; }
        public Byte? TypePersonDocument { get; set; }
        public Byte? TypePerson { get; set; }
        public byte? SecStatus { get; set; }

        //Datos de persona natural
        public int? PstID { get; set; }
        public int? PstBossID { get; set; }
        public int? NtpID { get; set; }
        public string NtpPaternalSurname { get; set; }
        public string NtpMaternalSurname { get; set; }
        public string NtpName { get; set; }
        public DateTime? NtpBirthDate { get; set; }
        public byte? TypeSex { get; set; }
        public string PrsObservation { get; set; }

        //Datos Persona Juridica
        public int? JrpID { get; set; }
        public string JrpName { get; set; }
        public string TypeSexText { get; set; }

        //Datos Laborales
        public int? TypeWorker { get; set; }
        public int? WkrID { get; set; }
        public int? CtrID { get; set; }
        public int? CtrStatus { get; set; }
        public Byte? IsInBlackList { get; set; }
        public int? TypePayroll { get; set; }
        public int? CtmID { get; set; }
        public string CtrStatusName { get; set; }
        public string MahMessage { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public Byte? TypeError { get; set; }


        //Datos Conductor
        public string NpdDocumentNumber { get; set; }
        public DateTime NpdDocumentEnd { get; set; }

        //PARAMETROS DE BUSQUEDA
        public Byte? IsValidation { get; set; }
        //PARAMETROS de Usuario
        public int? UsrID { get; set; }
        public int? UsrName { get; set; }

        public virtual GenNaturalPersonCE GenNatutalPerson { get; set; }
        public virtual GenJuridicPersonCE GenJuridicPerson { get; set; }
        public virtual List<GenPersonEmailCE> Emails { get; set; }
        public virtual List<GenPersonTelephoneCE> Telephones { get; set; }
        public virtual List<GenPersonAddressCE> Addresses { get; set; }

        public virtual GenDefinitionDetailCE TypePersonObject { get; set; }
        public virtual GenDefinitionDetailCE TypeDocumentObject { get; set; }

        public string UserSunExpertYSigrehu { get; set; }
        public string UserSAP { get; set; }
        public string UserScire { get; set; }
        public string UserWindows { get; set; }
        public string UserEmail { get; set; }
        public string UserSunshineCRM { get; set; }

    }
}
