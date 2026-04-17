using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.SafetyHealthAtWork.Domain;
using System;
using System.Collections.Generic;

namespace SunExpert.SafetyHealthAtWork.RepositoryInterface
{
    public partial interface ISafetyHealthAtWorkRepository : IRepositoryDev
    {
        DataTableAdapter HmnMedicalEvaluation_P(DataTableRequest dr);
        List<HmnMedicalEvaluationCE> HmnMedicalEvaluationByWorker_P(string PrsDocumentNumber);
        HmnMedicalEvaluationCE HmnMedicalEvaluationHistoryLast_P(string DocNumber);

        /// <summary>
        /// Cola en tiempo real de evaluaciones médicas validadas y pendientes.
        /// </summary>
        List<HmnMedicalEvaluationCE> HmnMedicalEvaluation_RealTime(
            DateTime? mevDate,
            int? areId,
            byte? mevStatus,
        string search = null);

        /// <summary>
        /// Obtiene el historial de cambios (versiones) de una evaluación médica.
        /// </summary>
        /// <param name="mevId">Identificador de la evaluación (MevID).</param>
        /// <returns>Lista de versiones de la historia clínica.</returns>
        List<HmnMedicalEvaluationHistoryCE> HmnMedicalEvaluationHistory_P(int mevId);
        void HmnMedicalEvaluation_ValidationHistory(ValidationHistory validationHistory);
        string GetNumerationCode(string PrsDocumentNumber);
    }
}
