using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Customize.TasVisit;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        Task TasVisit_save(TasVisit obj);
        DataTableAdapter TasVisitsToProducers_P(DataTableRequest obj);
        TasVisitsToProducers TasVisitsToProducers_save(TasVisitsToProducers obj);
        Task TasVisit_saveActivityCultural(TasVisitActivityCultural obj);
        Task TasVisit_savePerformedActivities(TasVisitPerformedActivities obj);
        Task TasVisit_saveApplication(TasVisitPerformedApplication obj);
        Task TasVisit_savePhenological(TasVisitStagePhenological obj);
        Task TasVisit_savePhytosanitaryEvaluation(TasVisitPhytosanitaryEvaluation obj);
        Task TasVisit_saveRecomendationHead(TasVisitRecomendationHead obj);
        Task TasVisit_saveInstallationEvaluation(TasVisitInstallationEvaluation obj);
        Task TasVisit_saveRecomendationObs(TasVisitRecomendationObs obj);
        DataTableAdapter TasVisit_P(DataTableRequest obj);
        DataTableAdapter TasVisitApplication_P(DataTableRequest obj);
        DataTableAdapter TasVisitPhenological_P(DataTableRequest obj);
        DataTableAdapter TasVisitPhytosanitaryEvaluation_P(DataTableRequest obj);
        List<TasVisitActivityCultural> TasVisitActivityCultural_P(TasVisitCE obj);
        List<TasVisitRecomendationCE> TasVisitRecomendation_L(TasVisitRecomendationHead dr);
        List<TasVisitProductApplicationCE> TasVisitProductApplication_L(TasVisitPerformedApplication dr);
        List<TasVisitInstallationEvaluationCE> TasVisitInstallationEvaluation_L(TasVisit dr);
        TasVisitCE TasVisitgetInfoVisitFarmLot(TasVisitCE vs);
        DataTableAdapter TasVisitRecomendationHead_P(DataTableRequest obj);
        DataTableAdapter TasVisitPerformedActivities_P(DataTableRequest obj);
        DataTableAdapter TasVisitRecomendationObs_P(DataTableRequest obj);
        TasVisitCE TasVisit_S(int VstID);
        List<TasVisitPerformedActivitiesHistoricalReportCE> TasVisitPerformedActivitiesHistoricalReport(int FltID, int CmaID);
        List<TasVisitPhytosanitaryEvaluationHistoricalReportCE> TasVisitPhytosanitaryEvaluationHistoricalReport(int FltID, int CmaID);
        List<TasVisitRecomendationHistoricalReportCE> TasVisitRecomendationHistoricalReport(int FltID, int CmaID);

        #region reporte tecnico
        TasPdfTechnicalSummaryCE TAS_RPT_TECHNICAL_SUMMARY_REPORT(TasVisitCE obj);
        DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_FACILITY_EVALUATION(TasVisitCE obj);

        DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PERFORMED_ACTIVITIES(TasVisitCE obj);

        DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_APPLICATIONS(TasVisitCE obj);

        DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_ACTIVITY(TasVisitCE obj);

        DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_APP(TasVisitCE obj);

        DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHENOLOGICAL_GRAPH(TasVisitCE obj);

        DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_EVALUATION_GRAPH(TasVisitCE obj);

        TasTechnicalVisitCE TasTechnicalSummaryReportAll(TasVisitCE obj);
        #endregion

        TasVisitCE TasVisit_L(int VstID);

        #region PDF Leyner
        TasVisitCE TasVisit_ById(TasVisitCE obj);
        #endregion

    }
}
