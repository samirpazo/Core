using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Customize.TasVisit;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasVisit_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisit_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTableAdapter TasVisitApplication_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitApplication_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public DataTableAdapter TasVisitPhytosanitaryEvaluation_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitPhytosanitaryEvaluation_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<TasVisitActivityCultural> TasVisitActivityCultural_P(TasVisitCE dr)
        {

            List<TasVisitActivityCultural> list = new List<TasVisitActivityCultural>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitActivityCultural_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<TasVisitRecomendationCE> TasVisitRecomendation_L(TasVisitRecomendationHead dr)
        {

            List<TasVisitRecomendationCE> list = new List<TasVisitRecomendationCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitRecomendation_L(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<TasVisitProductApplicationCE> TasVisitProductApplication_L(TasVisitPerformedApplication dr)
        {

            List<TasVisitProductApplicationCE> list = new List<TasVisitProductApplicationCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitProductApplication_L(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<TasVisitInstallationEvaluationCE> TasVisitInstallationEvaluation_L(TasVisit dr)
        {

            List<TasVisitInstallationEvaluationCE> list = new List<TasVisitInstallationEvaluationCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitInstallationEvaluation_L(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public TasVisitCE TasVisitgetInfoVisitFarmLot(TasVisitCE vs)
        {

            TasVisitCE visit = new TasVisitCE();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    visit = uow.TechnicalAssistanceRepository.TasVisitgetInfoVisitFarmLot(vs);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return visit;
        }
        public DataTableAdapter TasVisitPhenological_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitPhenological_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public DataTableAdapter TasVisitRecomendationHead_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitRecomendationHead_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTableAdapter TasVisitPerformedActivities_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitPerformedActivities_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTableAdapter TasVisitRecomendationObs_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitRecomendationObs_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public async Task TasVisit_save(TasVisit obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.VstID == 0)
                        uow.TechnicalAssistanceRepository.Add<TasVisit>(obj);
                    else
                    {
                        if (obj.TasVisitStagePhenologicals != null)
                        {
                            uow.TechnicalAssistanceRepository.Attach<TasVisitStagePhenological>(obj.TasVisitStagePhenologicals);
                        }
                        //if (obj.TasVisitRecomendations != null)
                        //{
                        //    uow.TechnicalAssistanceRepository.Attach<TasVisitRecomendation> (obj.TasVisitRecomendations);
                        //}
                        if (obj.TasVisitPhytosanitaryEvaluations != null)
                        {
                            uow.TechnicalAssistanceRepository.Attach<TasVisitPhytosanitaryEvaluation>(obj.TasVisitPhytosanitaryEvaluations);
                        }
                        if (obj.TasVisitPerformedApplications != null)
                        {
                            uow.TechnicalAssistanceRepository.Attach<TasVisitPerformedApplication>(obj.TasVisitPerformedApplications);
                        }
                        if (obj.TasVisitPerformedActivities != null)
                        {
                            uow.TechnicalAssistanceRepository.Attach<TasVisitPerformedActivities>(obj.TasVisitPerformedActivities);
                        }
                        if (obj.TasVisitInstallationEvaluations != null)
                        {
                            uow.TechnicalAssistanceRepository.Attach<TasVisitInstallationEvaluation>(obj.TasVisitInstallationEvaluations);
                        }
                        if (obj.TasVisitActivityCulturals != null)
                        {
                            uow.TechnicalAssistanceRepository.Attach<TasVisitActivityCultural>(obj.TasVisitActivityCulturals);
                        }


                        obj.TasVisitActivityCulturals = null;
                        obj.TasVisitInstallationEvaluations = null;
                        obj.TasVisitPerformedActivities = null;
                        obj.TasVisitPerformedApplications = null;
                        obj.TasVisitPhytosanitaryEvaluations = null;
                        //obj.TasVisitRecomendations = null;
                        obj.TasVisitStagePhenologicals = null;

                        uow.TechnicalAssistanceRepository.Attach<TasVisit>(obj);
                    }
                    //uow.SaveChangesTransaction();
                    await uow.SaveChangesTransactionAsync();

                    uow.TechnicalAssistanceRepository.AlertSuppliesNotAllow(obj.VstID, obj.UsrCreateID);

                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }

        public async Task TasVisit_saveActivityCultural(TasVisitActivityCultural obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {

                    if (obj.AcuID == 0)
                    {
                        uow.TechnicalAssistanceRepository.Add(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Attach(obj);

                    }
                    //uow.SaveChangesTransaction();                 
                    await uow.SaveChangesTransactionAsync();
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }

        public async Task TasVisit_savePerformedActivities(TasVisitPerformedActivities obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {

                    if (obj.PacID == 0)
                    {
                        uow.TechnicalAssistanceRepository.Add(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Attach(obj);

                    }
                    //uow.SaveChangesTransaction();
                    await uow.SaveChangesTransactionAsync();
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }
        public TasVisitCE TasVisit_S(int VstID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasVisit_S(VstID);

                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }

        public async Task TasVisit_saveApplication(TasVisitPerformedApplication obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PapID == 0)
                        uow.TechnicalAssistanceRepository.Add(obj);
                    else
                    {
                        var listProd = obj.TasVisitProductApplications;
                        obj.TasVisitProductApplications = null;

                        if (listProd != null)
                        {
                            foreach (var appl in listProd)
                            {
                                appl.PapID = obj.PapID;
                                if (appl.PpaID == 0)
                                {
                                    uow.TechnicalAssistanceRepository.Add(appl);
                                }
                                else
                                {
                                    uow.TechnicalAssistanceRepository.Attach(appl);
                                }
                            }
                        }

                        uow.TechnicalAssistanceRepository.Attach(obj);
                    }
                    //uow.SaveChangesTransaction();
                    await uow.SaveChangesTransactionAsync();

                    //uow.TechnicalAssistanceRepository.AlertSuppliesNotAllow(obj.VstID, obj.UsrCreateID);

                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }

        public async Task TasVisit_savePhenological(TasVisitStagePhenological obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.StpID == 0)
                        uow.TechnicalAssistanceRepository.Add(obj);
                    else
                    {


                        uow.TechnicalAssistanceRepository.Attach(obj);
                    }
                    //uow.SaveChangesTransaction();
                    await uow.SaveChangesTransactionAsync();
                    //uow.TechnicalAssistanceRepository.AlertSuppliesNotAllow(obj.VstID, obj.UsrCreateID);

                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }

        public async Task TasVisit_savePhytosanitaryEvaluation(TasVisitPhytosanitaryEvaluation obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PheID == 0)
                        uow.TechnicalAssistanceRepository.Add(obj);
                    else
                    {


                        uow.TechnicalAssistanceRepository.Attach(obj);
                    }
                    //uow.SaveChangesTransaction();
                    await uow.SaveChangesTransactionAsync();
                    //uow.TechnicalAssistanceRepository.AlertSuppliesNotAllow(obj.VstID, obj.UsrCreateID);

                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }
        public async Task TasVisit_saveRecomendationHead(TasVisitRecomendationHead obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RchID == 0)
                    {
                        uow.TechnicalAssistanceRepository.Add(obj);
                    }
                    else
                    {
                        var listProdRe = obj.TasVisitRecomendations;
                        obj.TasVisitRecomendations = null;

                        if (listProdRe != null)
                        {
                            foreach (var item in listProdRe)
                            {
                                item.RchID = obj.RchID;
                                if (item.RcmID == 0)
                                {
                                    uow.TechnicalAssistanceRepository.Add(item);
                                }
                                else
                                {
                                    uow.TechnicalAssistanceRepository.Attach(item);
                                }
                            }
                        }


                        uow.TechnicalAssistanceRepository.Attach(obj);
                    }
                    //uow.SaveChangesTransaction();
                    await uow.SaveChangesTransactionAsync();
                    //uow.TechnicalAssistanceRepository.AlertSuppliesNotAllow(obj.VstID, obj.UsrCreateID);

                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }

        public async Task TasVisit_saveInstallationEvaluation(TasVisitInstallationEvaluation obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.IneID == 0)
                    {
                        uow.TechnicalAssistanceRepository.Add(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Attach(obj);
                    }
                    //uow.SaveChangesTransaction();
                    await uow.SaveChangesTransactionAsync();
                    //uow.TechnicalAssistanceRepository.AlertSuppliesNotAllow(obj.VstID, obj.UsrCreateID);

                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }

        public async Task TasVisit_saveRecomendationObs(TasVisitRecomendationObs obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RobID == 0)
                    {
                        uow.TechnicalAssistanceRepository.Add(obj);
                    }
                    else
                    {
                        //uow.Entry(item).Property(u => u.Puntos).IsModified = true;

                        uow.TechnicalAssistanceRepository.Attach(obj);
                    }
                    //uow.SaveChangesTransaction();
                    await uow.SaveChangesTransactionAsync();
                    //uow.TechnicalAssistanceRepository.AlertSuppliesNotAllow(obj.VstID, obj.UsrCreateID);

                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }


        public List<TasVisitPerformedActivitiesHistoricalReportCE> TasVisitPerformedActivitiesHistoricalReport(int FltID, int CmaID)
        {

            List<TasVisitPerformedActivitiesHistoricalReportCE> list = new List<TasVisitPerformedActivitiesHistoricalReportCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitPerformedActivitiesHistoricalReport(FltID, CmaID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<TasVisitPhytosanitaryEvaluationHistoricalReportCE> TasVisitPhytosanitaryEvaluationHistoricalReport(int FltID, int CmaID)
        {

            List<TasVisitPhytosanitaryEvaluationHistoricalReportCE> list = new List<TasVisitPhytosanitaryEvaluationHistoricalReportCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitPhytosanitaryEvaluationHistoricalReport(FltID, CmaID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<TasVisitRecomendationHistoricalReportCE> TasVisitRecomendationHistoricalReport(int FltID, int CmaID)
        {

            List<TasVisitRecomendationHistoricalReportCE> list = new List<TasVisitRecomendationHistoricalReportCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitRecomendationHistoricalReport(FltID, CmaID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        #region reporte tecnico
        public TasPdfTechnicalSummaryCE TAS_RPT_TECHNICAL_SUMMARY_REPORT(TasVisitCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TAS_RPT_TECHNICAL_SUMMARY_REPORT(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public TasTechnicalVisitCE TasTechnicalSummaryReportAll(TasVisitCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasTechnicalSummaryReportAll(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #region PDF Leyner
        public TasVisitCE TasVisit_ById(TasVisitCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasVisit_ById(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_FACILITY_EVALUATION(TasVisitCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TAS_RPT_TECHNICAL_SUMMARY_REPORT_FACILITY_EVALUATION(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PERFORMED_ACTIVITIES(TasVisitCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PERFORMED_ACTIVITIES(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_APPLICATIONS(TasVisitCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_APPLICATIONS(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_ACTIVITY(TasVisitCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_ACTIVITY(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_APP(TasVisitCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_APP(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHENOLOGICAL_GRAPH(TasVisitCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHENOLOGICAL_GRAPH(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_EVALUATION_GRAPH(TasVisitCE obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_EVALUATION_GRAPH(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public TasVisitCE TasVisit_L(int VstID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasVisit_L(VstID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }
    }
}
