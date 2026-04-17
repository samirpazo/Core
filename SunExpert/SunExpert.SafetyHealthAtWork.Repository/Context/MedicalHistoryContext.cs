using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.SafetyHealthAtWork.Domain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.SafetyHealthAtWork.Repository
{
    public partial class SafetyHealthAtWorkContext
    {

        #region HmnMedicalEvaluation
        public DataTableAdapter HmnMedicalEvaluation_P(DataTableRequest dr)
        {
            HmnMedicalEvaluationFilter obj = dr.GetFilter<HmnMedicalEvaluationFilter>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "ShwMedicalHistory_P",
             SqlHelper.SqlParameter("Length", dr.length)
                    , SqlHelper.SqlParameter("Start", dr.start)
                     , SqlHelper.SqlParameter("Column", dr.orderColumn)
                      , SqlHelper.SqlParameter("Dir", dr.orderDir)
                       , SqlHelper.SqlParameter("Search", dr.searchText)
                     , SqlHelper.SqlParameter("MevDate", obj.MevDate)
                     , SqlHelper.SqlParameter("MevStatus", obj.MevStatus)

           );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(dr.draw, ObjContext.Translate<MedicalHistoryCE>(reader).ToList(), rt);
            return da;
        }

        /// <summary>
        /// Devuelve la cola en tiempo real de historias médicas validadas y pendientes de impresión.
        /// Filtros opcionales por fecha, área y estado de aptitud.
        /// </summary>
        public List<HmnMedicalEvaluationCE> HmnMedicalEvaluation_RealTime(
            DateTime? mevDate,
            int? areId,
            byte? mevStatus,
            string search = null)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnMedicalEvaluation_RealTime",
                SqlHelper.SqlParameter("MevDate", mevDate),
                SqlHelper.SqlParameter("AreID", areId),
                SqlHelper.SqlParameter("MevStatus", mevStatus),
                SqlHelper.SqlParameter("Search",search));

            return ObjContext.Translate<HmnMedicalEvaluationCE>(reader).ToList();
        }

        public HmnMedicalEvaluationCE HmnMedicalEvaluation_Record(int MevID)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "ShwMedicalEvaluationExtendCE_Record",
                SqlHelper.SqlParameter("MevID", MevID));
            HmnMedicalEvaluationCE hist = ObjContext.Translate<HmnMedicalEvaluationCE>(reader).FirstOrDefault();

            return hist;
        }

        public List<HmnMedicalEvaluationCE> HmnMedicalEvaluationByWorker_P(string PrsDocumentNumber)
        
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnMedicalHistoryByWorker_P",
                SqlHelper.SqlParameter("PrsDocumentNumber", PrsDocumentNumber));
            List<HmnMedicalEvaluationCE> list = ObjContext.Translate<HmnMedicalEvaluationCE>(reader).ToList();
            return list;
        }

        public HmnMedicalEvaluationCE HmnMedicalEvaluationLast_P(string DocNumber)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "ShwMedicalHistory_Last",
                SqlHelper.SqlParameter("PrsDocumentNumber", DocNumber));
            HmnMedicalEvaluationCE hist = ObjContext.Translate<HmnMedicalEvaluationCE>(reader).FirstOrDefault();
            return hist;
        }

        public string GetNumerationCode(string PrsDocumentNumber)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnMedicalEvaluation_GetNumerationCode",
                SqlHelper.SqlParameter("PrsDocumentNumber", PrsDocumentNumber));
            string code = ObjContext.Translate<string>(reader).FirstOrDefault();
            return code;
        }

        #endregion

        #region historial de historias
        /// <summary>
        /// Devuelve el historial de cambios de una evaluación médica (todas las versiones almacenadas en HmnMedicalEvaluationHistory).
        /// </summary>
        /// <param name="mevId">Identificador de la evaluación médica (MevID).</param>
        /// <returns>Lista de versiones de la historia clínica.</returns>
        public List<HmnMedicalEvaluationHistoryCE> HmnMedicalEvaluationHistory_P(int mevId)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnMedicalEvaluationHistory_P",
                SqlHelper.SqlParameter("MevID", mevId));

            List<HmnMedicalEvaluationHistoryCE> list = ObjContext.Translate<HmnMedicalEvaluationHistoryCE>(reader).ToList();
            return list;
        }

        public void HmnMedicalEvaluation_ValidationHistory(ValidationHistory validationHistory)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnMedicalEvaluation_ValidationHistory",
                SqlHelper.SqlParameter("MevID", validationHistory.MevID),
                SqlHelper.SqlParameter("MevIndications", validationHistory.MevIndications),
                SqlHelper.SqlParameter("DocValidateID", validationHistory.DocValidateID)
                );
        }
        #endregion
    }
}
