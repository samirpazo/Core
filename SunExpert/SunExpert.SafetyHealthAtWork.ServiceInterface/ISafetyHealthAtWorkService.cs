using SunExpert.Helper.Plugin;
using SunExpert.SafetyHealthAtWork.Domain;
using System;
using System.Collections.Generic;
using System.Collections.Generic;

namespace SunExpert.SafetyHealthAtWork.ServiceInterface
{
    public partial interface ISafetyHealthAtWorkService
    {
        void HmnMedicalEvaluation_Save(HmnMedicalEvaluation obj);
        DataTableAdapter HmnMedicalEvaluation_P(DataTableRequest dr);
        List<HmnMedicalEvaluationCE> HmnMedicalEvaluationByWorker_P(string PrsDocumentNumber);
        HmnMedicalEvaluationCE HmnMedicalEvaluationLast_P(string DocNumber);
        void HmnMedicalEvaluation_ValidationHistory(ValidationHistory validationHistory);
        List<HmnMedicalEvaluationHistoryCE> HmnMedicalEvaluationHistory_P(int mevId);

        List<HmnMedicalEvaluationCE> HmnMedicalEvaluation_RealTime(
            DateTime? mevDate,
            int? areId,
            byte? mevStatus,
        string search = null);
        string GetNumerationCode(string PrsDocumentNumber);
    }
}
