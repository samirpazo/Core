using System;

namespace SunExpert.SafetyHealthAtWork.Domain
{
    public class HmnMedicalEvaluationHistoryCE
    {
        public int MehID { get; set; }
        public int MevID { get; set; }
        public DateTime MevDate { get; set; }
        public TimeSpan? MevTime { get; set; }
        public string MevDocumentNumber { get; set; }
        public DateTime NtpBirthDate { get; set; }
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

        public bool MevIsAllergy { get; set; }
        public bool MevFoodAllergy { get; set; }
        public string MevFoodAllergyText { get; set; }
        public bool MevMedicationAllergy { get; set; }
        public string MevMedicationAllergyText { get; set; }
        public bool MevIsTuberculosis { get; set; }
        public bool MevIsChronicBronchitis { get; set; }
        public bool MevIsSeizures { get; set; }
        public bool MevIsDiabetes { get; set; }
        public bool MevIsBloodPressure { get; set; }
        public bool MevIsNeoplasm { get; set; }
        public bool MevIsAsthma { get; set; }
        public bool MevIsHepatitis { get; set; }
        public bool MevIsEts { get; set; }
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
        public bool MevAlcoholType { get; set; }
        public byte TypeAlcohol { get; set; }
        public byte TypeAlcoholFrequency { get; set; }

        public bool MevTobaccoType { get; set; }
        public byte TypeTobacco { get; set; }
        public byte TypeTobaccoFrequency { get; set; }

        public byte? MevAccident1 { get; set; }
        public string MevAccidentDescription1 { get; set; }
        public int? MevAccidentYear1 { get; set; }
        public byte? MevAccidentDaysLost1 { get; set; }
        public byte? MevAccident2 { get; set; }
        public string MevAccidentDescription2 { get; set; }
        public int? MevAccidentYear2 { get; set; }
        public byte? MevAccidentDaysLost2 { get; set; }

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
        public decimal MevSize { get; set; }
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

        public bool MevPhysicalHead { get; set; }
        public bool MevPhysicalSkin { get; set; }
        public bool MevPhysicalEyes { get; set; }
        public bool MevPhysicalNose { get; set; }
        public bool MevPhysicalEars { get; set; }
        public bool MevPhysicalMouth { get; set; }
        public bool MevPhysicalChest { get; set; }
        public bool MevPhysicalCardiovascular { get; set; }
        public bool MevPhysicalAbdomen { get; set; }
        public bool MevPhysicalGenitourinary { get; set; }
        public bool MevPhysicalOsteomuscular { get; set; }
        public bool MevPhysicalColumn { get; set; }
        public bool MevPhysicalMembersUpper { get; set; }
        public bool MevPhysicalHands { get; set; }
        public bool MevPhysicalMembersLower { get; set; }
        public bool MevPhysicalMarcha { get; set; }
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


        public string TypeDiagnosis { get; set; }
        public string MevDescriptionDiagnosis { get; set; }
        public string MevDescriptionReevaluation { get; set; }
        public string MevReevaluationFile { get; set; }
        public string TypeRecommendations { get; set; }
        public string MevRecommendations { get; set; }
        public bool MevHasRiskFactors { get; set; }
        public string MevRiskFactors { get; set; }
        public bool MevDiet { get; set; }
        public bool MevPregnant { get; set; }


        public byte MevStatus { get; set; }
        public int? UsrMedicID { get; set; }
        public int? UsrNurseID { get; set; }

        //consentimiento
        public string MevFingerPrintPatient { get; set; }
        public string MevSignaturePatient { get; set; }

        //validacion
        public string MevIndications { get; set; }
        public byte? StatusInd { get; set; }
        public int? DocValidateID { get; set; }

        // Campos de auditoría
        public int SecRowVersion { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        //adicionales
        public string MevStatusName { get; set; }
        public string MevStatusColor { get; set; }
        public string TypeCivilName { get; set; }
        public string TypeEducationName { get; set; }
        public string TypeExpMesureName { get; set; }
        public string TypeAlcoholName { get; set; }
        public string TypeAlcoholFrecuencyName { get; set; }
        public string TypeTobaccoName { get; set; }
        public string TypeTobaccoFrecuencyName { get; set; }
        public string TypeLevelAppetiteName { get; set; }
        public string TypeLevelThirstName { get; set; }
        public string TypeLevelUrineName { get; set; }
        public string TypeLevelDepositionsName { get; set; }
        public string TypeLevelSleepName { get; set; }
        public string TypeLevelLostWeightName { get; set; }

        public string MevVisualFarRightName { get; set; }
        public string MevVisualFarRightLenseName { get; set; }
        public string MevVisualNearRightName { get; set; }
        public string MevVisualNearRightLenseName { get; set; }
        public string MevVisualFarLeftName { get; set; }
        public string MevVisualFarLeftLenseName { get; set; }
        public string MevVisualNearLeftName { get; set; }
        public string MevVisualNearLeftLenseName { get; set; }

        public string TypeDiagnosisDescription { get; set; }
        public string TypeAnamnesisDescription { get; set; }
        public string MevDescriptionRiskFactors { get; set; }
        public string TypeRiskFactorsDescription { get; set; }
        public string TypeRecommendationsDescription { get; set; }
        public string DocName { get; set; }
        public string NurseName { get; set; }
    }
}
