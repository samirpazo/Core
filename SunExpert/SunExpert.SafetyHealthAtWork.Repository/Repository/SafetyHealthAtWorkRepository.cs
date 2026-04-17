using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;
using SunExpert.SafetyHealthAtWork.Domain;
using SunExpert.SafetyHealthAtWork.Repository;
using SunExpert.SafetyHealthAtWork.RepositoryInterface;
using System;
using System.Collections.Generic;

namespace SunExpert.SafetyHealthAtWork
{
    public class SafetyHealthAtWorkRepository : RepositoryDev, ISafetyHealthAtWorkRepository
    {
        #region Variables
        protected SafetyHealthAtWorkContext _DbContext;
        #endregion
        public SafetyHealthAtWorkRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (SafetyHealthAtWorkContext)context;
        }


        public DataTableAdapter HmnMedicalEvaluation_P(DataTableRequest dr)
        {
            return _DbContext.HmnMedicalEvaluation_P(dr);
        }


        public List<HmnMedicalEvaluationCE> HmnMedicalEvaluationByWorker_P(string PrsDocumentNumber)
        {
            return _DbContext.HmnMedicalEvaluationByWorker_P(PrsDocumentNumber);
        }

        public HmnMedicalEvaluationCE HmnMedicalEvaluationHistoryLast_P(string DocNumber)
        {
            return _DbContext.HmnMedicalEvaluationLast_P(DocNumber);
        }

        public List<HmnMedicalEvaluationHistoryCE> HmnMedicalEvaluationHistory_P(int mevId)
        {
            return _DbContext.HmnMedicalEvaluationHistory_P(mevId);
        }

        public List<HmnMedicalEvaluationCE> HmnMedicalEvaluation_RealTime(
            DateTime? mevDate,
            int? areId,
            byte? mevStatus,
        string search = null)
        {
            return _DbContext.HmnMedicalEvaluation_RealTime(mevDate, areId, mevStatus,search);
        }

        public void HmnMedicalEvaluation_ValidationHistory(ValidationHistory validationHistory)
        {
             _DbContext.HmnMedicalEvaluation_ValidationHistory(validationHistory);
        }

        public string GetNumerationCode(string PrsDocumentNumber)
        {
            return _DbContext.GetNumerationCode(PrsDocumentNumber);
        }
    }
}
