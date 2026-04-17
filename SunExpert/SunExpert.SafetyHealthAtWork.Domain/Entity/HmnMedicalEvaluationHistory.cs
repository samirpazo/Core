using System;

namespace SunExpert.SafetyHealthAtWork.Domain
{
    public class HmnMedicalEvaluationHistory
    {
        public int MevID { get; set; }
        public DateTime MevDate { get; set; }
        public TimeSpan? MevTime { get; set; }
        public string MevDocumentNumber { get; set; }
        public int? NtpID { get; set; }
        public string NtpFullName { get; set; }
        public byte TypeSex { get; set; }
        public byte NtpAge { get; set; }
        public byte TypeCivilStatus { get; set; }
        public byte TypeEducationLevel { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string MevPhoneNumber { get; set; }
        public int? AreID { get; set; }
        public string AreName { get; set; }
        public byte MevExpQuantity { get; set; }
        public byte? TypeExpMesure { get; set; }

        public byte MevChildLiving { get; set; }
        public byte MevChildDead { get; set; }
        public byte MevFetalDeaths { get; set; }
        public byte MevChildAborted { get; set; }
        public byte MevChildDepend { get; set; }

        public byte MevIsAllergy { get; set; }
        public byte MevFoodAllergy { get; set; }
        public string MevFoodAllergyText { get; set; }
        public byte MevMedicationAllergy { get; set; }
        public string MevMedicationAllergyText { get; set; }
        public byte MevIsTuberculosis { get; set; }
        public byte MevIsChronicBronchitis { get; set; }
        public byte MevIsSeizures { get; set; }
        public byte MevIsDiabetes { get; set; }
        public byte MevIsBloodPressure { get; set; }
        public byte MevIsNeoplasm { get; set; }
        public byte MevIsAsthma { get; set; }
        public byte MevIsHepatitis { get; set; }
        public byte MevIsEts { get; set; }
        public string MevDescriptionSurgery { get; set; }
        public string MevOtherPathology { get; set; }
        public string MevFamilyAntecedents { get; set; }
        public string MevObservationPathology { get; set; }
        public string MevDateFUR { get; set; }
        public string MevMAC { get; set; }

        //examen mental
        public byte MevMentalPresentation { get; set; }
        public byte MevMentalLucidity { get; set; }
        public byte MevMentalPosture { get; set; }
        public byte MevMentalThought { get; set; }
        public byte MevMentalLanguage { get; set; }
        public byte MevMentalPerception { get; set; }
        public byte MevMentalPitch { get; set; }
        public byte MevMentalMemory { get; set; }
        public byte MevMentalArticulation { get; set; }
        public byte MevMentalInteligence { get; set; }
        public byte MevMentalOrientationTime { get; set; }
        public string MevMentalPsychologicalAnt { get; set; }
        public byte MevMentalOrientationSpace { get; set; }
        public string MevMentalPsychiatricAnt { get; set; }
        public byte MevMentalOrientationPerson { get; set; }

        //habitos nocivos
        public byte MevAlcoholType { get; set; }
        public byte TypeAlcohol { get; set; }
        public byte MevAlcoholQuantity { get; set; }
        public byte TypeAlcoholMeasureUnit { get; set; }
        public byte TypeAlcoholFrequency { get; set; }

        public byte MevTobaccoType { get; set; }
        public byte TypeTobacco { get; set; }
        public byte MevTobaccoQuantity { get; set; }
        public byte TypeTobaccoMeasureUnit { get; set; }
        public byte TypeTobaccoFrequency { get; set; }

        public byte MevAccident1 { get; set; }
        public string MevAccidentDescription1 { get; set; }
        public int MevAccidentYear1 { get; set; }
        public byte MevAccidentDaysLost1 { get; set; }
        public byte MevAccident2 { get; set; }
        public string MevAccidentDescription2 { get; set; }
        public int MevAccidentYear2 { get; set; }
        public byte MevAccidentDaysLost2 { get; set; }

        public byte TypeLevelAppetite { get; set; }
        public byte TypeLevelThirst { get; set; }
        public byte TypeLevelUrine { get; set; }
        public byte TypeLevelDepositions { get; set; }
        public byte TypeLevelSleep { get; set; }
        public byte TypeLevelLostWeight { get; set; }

        //evaluacion medica
        public byte MevHeartRate { get; set; }
        public byte MevBreathingFrecuency { get; set; }
        public decimal MevTemperature { get; set; }
        public byte MevOxygenSaturation { get; set; }
        public byte MevPASistol { get; set; }
        public byte MevPADiastol { get; set; }
        public byte MevSize { get; set; }
        public decimal MevWeight { get; set; }
        public decimal MevBMI { get; set; }

        public byte? TypeAnamnesis { get; set; }
        public string MevDescriptionAnamnesis { get; set; }

        //agudeza visual
        public byte MevVisualFarRight { get; set; }
        public byte MevVisualFarRightLense { get; set; }
        public byte MevVisualNearRight { get; set; }
        public byte MevVisualNearRightLense { get; set; }
        public byte MevVisualFarLeft { get; set; }
        public byte MevVisualFarLeftLense { get; set; }
        public byte MevVisualNearLeft { get; set; }
        public byte MevVisualNearLeftLense { get; set; }

        public byte MevPhysicalHead { get; set; }
        public byte MevPhysicalSkin { get; set; }
        public byte MevPhysicalEyes { get; set; }
        public byte MevPhysicalNose { get; set; }
        public byte MevPhysicalEars { get; set; }
        public byte MevPhysicalMouth { get; set; }
        public byte MevPhysicalChest { get; set; }
        public byte MevPhysicalCardiovascular { get; set; }
        public byte MevPhysicalAbdomen { get; set; }
        public byte MevPhysicalGenitourinary { get; set; }
        public byte MevPhysicalOsteomuscular { get; set; }
        public byte MevPhysicalColumn { get; set; }
        public byte MevPhysicalMembersUpper { get; set; }
        public byte MevPhysicalHands { get; set; }
        public byte MevPhysicalMembersLower { get; set; }
        public byte MevPhysicalMarcha { get; set; }
        public string MevHeadDesc { get; set; }
        public string MevSkinDesc { get; set; }
        public string MevEyesDesc { get; set; }
        public string MevNoseDesc { get; set; }
        public string MevEarsDesc { get; set; }
        public string MevMouthDesc { get; set; }
        public string MevChestDesc { get; set; }
        public string MevCardiovascularDesc { get; set; }
        public string MevAbdomenDesc { get; set; }
        public string MevGenitourinaryDesc { get; set; }
        public string MevOsteomuscularDesc { get; set; }
        public string MevColumnDesc { get; set; }
        public string MevMemberUpperDesc { get; set; }
        public string MevHandsDesc { get; set; }
        public string MevMemberLowerDesc { get; set; }
        public string MevMarchaDesc { get; set; }


        public byte? TypeDiagnosis { get; set; }
        public string MevDescriptionDiagnosis { get; set; }
        public string MevDescriptionReevaluation { get; set; }
        public string MevReevaluationFile { get; set; }
        public byte TypeRecommendations { get; set; }
        public string MevRecommendations { get; set; }
        public byte MevHasRiskFactors { get; set; }
        public byte? MevRiskFactors { get; set; }
        public byte MevDiet { get; set; }
        public byte MevPregnant { get; set; }


        public byte MevStatus { get; set; }
        public int? UsrMedicID { get; set; }
        public int? UsrNurseID { get; set; }
        //consentimiento
        public string MevFingerPrintPatient { get; set; }
        public string MevSignaturePatient { get; set; }

        // Campos de auditoría
        public int SecRowVersion { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
