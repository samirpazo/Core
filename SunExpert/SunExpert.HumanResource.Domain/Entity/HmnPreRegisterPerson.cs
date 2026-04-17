using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnPreRegisterPerson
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
        public int NumDoceVaccine { get; set; }
        public DateTime? DateLastVaccine { get; set; }
        public DateTime? DateInduction { get; set; }
        public byte? TypeTurnInduction { get; set; }
        public byte? TypeInductionAssistance { get; set; }
        public DateTime? DateContrat { get; set; }
        public int SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public int AreID { get; set; }
        public int PrzID { get; set; }
        public int PszID { get; set; }


        /*TopicDate,TypeTopicDiagnosis,
TopicObservation,NameLastVaccine,NumDoceVaccine,DateLastVaccine,DateInduction,TypeTurnInduction,
        InductionAssistance,
DateContrat,SecCreate,SecStatus,UsrCreateID,AreID, UbgID*/
    }
}
