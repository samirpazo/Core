using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnPreRegisterPersonCE
    {
        public int PrpID { get; set; }
        public byte? TypePersonDocument { get; set; }
        public string PrsDocumentNumber { get; set; }
        public DateTime? DateIssuanseDocument { get; set; }
        public DateTime? DateIncription { get; set; }
        public string PrpPaternalSurname { get; set; }
        public string PrpMaternalSurname { get; set; }
        public string PrpName { get; set; }
        public DateTime? PrpBirthDate { get; set; }
        public byte? TypeSex { get; set; }
        public string Phone { get; set; }
        public string PhoneTwo { get; set; }
        public byte? TypeSituation { get; set; }
        public byte? TypeTurn { get; set; }
        public string Experience { get; set; }
        public byte? TypeInstructionDegree { get; set; }
        public byte? TypeProfession { get; set; }
        public DateTime? TopicDate { get; set; }
        public byte? TypeTopicDiagnosis { get; set; }
        public string TopicObservation { get; set; }


        public string NameLastVaccine { get; set; }
        public byte? NumDoceVaccine { get; set; }
        public DateTime? DateLastVaccine { get; set; }
        public DateTime? DateInduction { get; set; }
        public byte? TypeTurnInduction { get; set; }
        public string InductionAssistance { get; set; }
        public DateTime? DateContrat { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? AreID { get; set; }
        public int PrzID { get; set; }
        public int PszID { get; set; }


        public string AreName { get; set; }
        public string PrzDescription { get; set; }
        public string PszDescription { get; set; }

        //definiciones
        public string TypeSexName { get; set; }
        public string TypeSituationName { get; set; }
        public string TypeTurnName { get; set; }
        public string TypeInstructionDegreeName { get; set; }
        public string TypeProfessionName { get; set; }

    }
}
