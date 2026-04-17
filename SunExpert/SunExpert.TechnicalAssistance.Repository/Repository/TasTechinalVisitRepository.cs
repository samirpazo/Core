using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Customize.TasVisit;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region CargaProgramación de visitas por supervisor
        public List<TasTechnicalVisitCE> TasTechnicalVisitByNtpIDByDate(TasTechnicalVisitCE obj)
        {
            return _DbContext.TasTechnicalVisitByNtpIDByDate(obj);
        }
        public DataTableAdapter TasVisit_P(DataTableRequest obj)
        {
            return _DbContext.TasVisit_P(obj);
        }
        public DataTableAdapter TasVisitApplication_P(DataTableRequest obj)
        {
            return _DbContext.TasVisitApplication_P(obj);
        }
        public DataTableAdapter TasVisitPhenological_P(DataTableRequest obj)
        {
            return _DbContext.TasVisitPhenological_P(obj);
        }
        public DataTableAdapter TasVisitRecomendationHead_P(DataTableRequest obj)
        {
            return _DbContext.TasVisitRecomendationHead_P(obj);
        }
        public DataTableAdapter TasVisitPerformedActivities_P(DataTableRequest obj)
        {
            return _DbContext.TasVisitPerformedActivities_P(obj);
        }
        public DataTableAdapter TasVisitRecomendationObs_P(DataTableRequest obj)
        {
            return _DbContext.TasVisitRecomendationObs_P(obj);
        }

        public DataTableAdapter TasVisitPhytosanitaryEvaluation_P(DataTableRequest obj)
        {
            return _DbContext.TasVisitPhytosanitaryEvaluation_P(obj);
        }
        public TasVisitCE TasVisit_S(int VstID)
        {
            return _DbContext.TasVisit_S(VstID);
        }
        public List<TasVisitActivityCultural> TasVisitActivityCultural_P(TasVisitCE obj)
        {
            return _DbContext.TasVisitActivityCultural_P(obj);
        }
        public List<TasVisitRecomendationCE> TasVisitRecomendation_L(TasVisitRecomendationHead dr)
        {
            return _DbContext.TasVisitRecomendation_L(dr);
        }
        public List<TasVisitProductApplicationCE> TasVisitProductApplication_L(TasVisitPerformedApplication dr)
        {
            return _DbContext.TasVisitProductApplication_L(dr);
        }
        public List<TasVisitInstallationEvaluationCE> TasVisitInstallationEvaluation_L(TasVisit dr)
        {
            return _DbContext.TasVisitInstallationEvaluation_L(dr);
        }
        public TasVisitCE TasVisitgetInfoVisitFarmLot(TasVisitCE vs)
        {
            return _DbContext.TasVisitgetInfoVisitFarmLot(vs);
        }

        public List<TasVisitPerformedActivitiesHistoricalReportCE> TasVisitPerformedActivitiesHistoricalReport(int FltID, int CmaID)
        {
            return _DbContext.TasVisitPerformedActivitiesHistoricalReport(FltID, CmaID);
        }

        public List<TasVisitPhytosanitaryEvaluationHistoricalReportCE> TasVisitPhytosanitaryEvaluationHistoricalReport(int FltID, int CmaID)
        {
            return _DbContext.TasVisitPhytosanitaryEvaluationHistoricalReport(FltID, CmaID);
        }

        public List<TasVisitRecomendationHistoricalReportCE> TasVisitRecomendationHistoricalReport(int FltID, int CmaID)
        {
            return _DbContext.TasVisitRecomendationHistoricalReport(FltID, CmaID);
        }

        #endregion
        #region TasSubSector
        public List<TasTechnicalVisit> TasSubSector_P(TasTechnicalVisitCE obj)
        {
            return null;

        }

        #endregion

        #region reporte tecnico
        public TasPdfTechnicalSummaryCE TAS_RPT_TECHNICAL_SUMMARY_REPORT(TasVisitCE obj)
        {
            return _DbContext.TAS_RPT_TECHNICAL_SUMMARY_REPORT(obj);
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_FACILITY_EVALUATION(TasVisitCE obj)
        {
            return _DbContext.TAS_RPT_TECHNICAL_SUMMARY_REPORT_FACILITY_EVALUATION(obj);
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PERFORMED_ACTIVITIES(TasVisitCE obj)
        {
            return _DbContext.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PERFORMED_ACTIVITIES(obj);
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_APPLICATIONS(TasVisitCE obj)
        {
            return _DbContext.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_APPLICATIONS(obj);
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_ACTIVITY(TasVisitCE obj)
        {
            return _DbContext.TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_ACTIVITY(obj);
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_APP(TasVisitCE obj)
        {
            return _DbContext.TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_APP(obj);
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHENOLOGICAL_GRAPH(TasVisitCE obj)
        {
            return _DbContext.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHENOLOGICAL_GRAPH(obj);
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_EVALUATION_GRAPH(TasVisitCE obj)
        {
            return _DbContext.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_EVALUATION_GRAPH(obj);
        }

        public TasTechnicalVisitCE TasTechnicalSummaryReportAll(TasVisitCE obj)
        {
            return _DbContext.TasTechnicalSummaryReportAll(obj);
        }

        #endregion

        public TasVisitCE TasVisit_L(int VstID)
        {
            return _DbContext.TasVisit_L(VstID);
        }

        public DataTableAdapter TasVisitsToProducers_P(DataTableRequest dt)
        {
            return _DbContext.TasVisitsToProducers_P(dt);
        }

        #region PDF Leyner
        public TasVisitCE TasVisit_ById(TasVisitCE obj)
        {
            return _DbContext.TasVisit_ById(obj);
        }
        #endregion

    }
}
