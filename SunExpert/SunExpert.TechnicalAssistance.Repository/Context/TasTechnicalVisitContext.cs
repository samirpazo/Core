using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Customize.TasVisit;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;
using SunExpert.TechnicalAssistance.Domain.Filter;
using System.Collections.Generic;
using System.Data;
using System.Linq;
namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasTechnicalVisitByPagination(DataTableRequest dt)
        {
            var fl = dt.GetFilter<TasTechnicalVisitCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTechnicalVisit_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", fl.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", fl.DateEnd)
                , SqlHelper.SqlParameter("TvSupervisorPrsID", fl.TvSupervisorPrsID)
                , SqlHelper.SqlParameter("TypeVisit", fl.TypeVisit)
                , SqlHelper.SqlParameter("StateVisit", fl.StateVisit)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<TasTechnicalVisitCE> list = ObjContext.Translate<TasTechnicalVisitCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<TasTechnicalVisitListEventCE> TasTechnicalVisitLE(DataTableRequest dt)
        {
            var fl = dt.GetFilter<TasTechnicalVisitListEventFilter>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "TasTechnicalVisit_LE"
                , SqlHelper.SqlParameter("DateBegin", fl.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", fl.DateEnd)
              //, SqlHelper.SqlParameter("isAdmin", isAdmin)
              //, SqlHelper.SqlParameter("PstID", PstID)
              );

            List<TasTechnicalVisitListEventCE> list = ObjContext.Translate<TasTechnicalVisitListEventCE>(reader).ToList();

            return list;
        }

        public TasVisitCE TasVisit_S(int VstID)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisit_S"
                , SqlHelper.SqlParameter("VstID", VstID)
            );

            TasVisitCE list = ObjContext.Translate<TasVisitCE>(reader).FirstOrDefault();
            reader.NextResult();
            list.TasVisitActivityCulturals = ObjContext.Translate<TasVisitActivityCulturalCE>(reader).ToList();
            reader.NextResult();
            list.TasVisitInstallationEvaluations = ObjContext.Translate<TasVisitInstallationEvaluationCE>(reader).ToList();
            reader.NextResult();
            list.TasVisitPerformedActivities = ObjContext.Translate<TasVisitPerformedActivitiesCE>(reader).ToList();
            reader.NextResult();
            list.TasVisitPerformedApplications = ObjContext.Translate<TasVisitPerformedApplicationCE>(reader).ToList();
            reader.NextResult();
            list.TasVisitPhytosanitaryEvaluations = ObjContext.Translate<TasVisitPhytosanitaryEvaluationCE>(reader).ToList();
            reader.NextResult();
            list.TasVisitRecomendations = ObjContext.Translate<TasVisitRecomendationCE>(reader).ToList();
            reader.NextResult();
            list.TasVisitStagePhenologicals = ObjContext.Translate<TasVisitStagePhenologicalCE>(reader).ToList();
            return list;
        }
        public DataTableAdapter TasVisit_P(DataTableRequest dt)
        {
            TasVisitCE vst = dt.GetFilter<TasVisitCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisit_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                  , SqlHelper.SqlParameter("VstBeginDate", vst.VstBeginDate)
                  , SqlHelper.SqlParameter("VstEndDate", vst.VstEndDate)
                   , SqlHelper.SqlParameter("VstSupervisorPrsID", vst.VstSupervisorPrsID)
                   , SqlHelper.SqlParameter("CmaID", vst.CmaID)
                   , SqlHelper.SqlParameter("TypeCultive", vst.TypeCultive)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<TasVisitCE> list = ObjContext.Translate<TasVisitCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public DataTableAdapter TasVisitApplication_P(DataTableRequest dt)
        {
            TasVisitCE vst = dt.GetFilter<TasVisitCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitApplication_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                  , SqlHelper.SqlParameter("VstID", vst.VstID)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<TasVisitPerformedApplicationCE> list = ObjContext.Translate<TasVisitPerformedApplicationCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public DataTableAdapter TasVisitPhenological_P(DataTableRequest dt)
        {
            TasVisitCE vst = dt.GetFilter<TasVisitCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitPhenological_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                  , SqlHelper.SqlParameter("VstID", vst.VstID)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<TasVisitStagePhenologicalCE> list = ObjContext.Translate<TasVisitStagePhenologicalCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public DataTableAdapter TasVisitRecomendationHead_P(DataTableRequest dt)
        {
            TasVisitCE vst = dt.GetFilter<TasVisitCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitRecomendationHead_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                  , SqlHelper.SqlParameter("VstID", vst.VstID)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<TasVisitRecomendationHeadCE> list = ObjContext.Translate<TasVisitRecomendationHeadCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public DataTableAdapter TasVisitPerformedActivities_P(DataTableRequest dt)
        {
            TasVisitCE vst = dt.GetFilter<TasVisitCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitPerformedActivities_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                  , SqlHelper.SqlParameter("VstID", vst.VstID)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<TasVisitPerformedActivitiesCE> list = ObjContext.Translate<TasVisitPerformedActivitiesCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public DataTableAdapter TasVisitRecomendationObs_P(DataTableRequest dt)
        {
            TasVisitCE vst = dt.GetFilter<TasVisitCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitRecomendationObs_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                  , SqlHelper.SqlParameter("VstID", vst.VstID)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<TasVisitRecomendationObsCE> list = ObjContext.Translate<TasVisitRecomendationObsCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public DataTableAdapter TasVisitPhytosanitaryEvaluation_P(DataTableRequest dt)
        {
            TasVisitCE vst = dt.GetFilter<TasVisitCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitPhytosanitaryEvaluation_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                  , SqlHelper.SqlParameter("VstID", vst.VstID)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<TasVisitPhytosanitaryEvaluationCE> list = ObjContext.Translate<TasVisitPhytosanitaryEvaluationCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public DataTableAdapter TasVisitSuppliesNotAllowedByPagination(DataTableRequest dt)
        {
            TasTechnicalVisitCE usr = dt.GetFilter<TasTechnicalVisitCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitSuppliesNotAllowed_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<TasTechnicalVisitCE> list = ObjContext.Translate<TasTechnicalVisitCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<TasVisitArticleCE> TasMaterialV(int TvID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitArticle_List"
                , SqlHelper.SqlParameter("@TvID", TvID)
                );
            List<TasVisitArticleCE> list = ObjContext.Translate<TasVisitArticleCE>(reader).ToList();
            return list;
        }

        public List<TasVisitActivityCultural> TasVisitActivityCultural_P(TasVisitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitActivityCultural_L"
                , SqlHelper.SqlParameter("@VstID", obj.VstID)
                );
            List<TasVisitActivityCultural> list = ObjContext.Translate<TasVisitActivityCultural>(reader).ToList();
            return list;
        }
        public List<TasVisitRecomendationCE> TasVisitRecomendation_L(TasVisitRecomendationHead obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitRecomendation_L"
                , SqlHelper.SqlParameter("@RchID", obj.RchID)
                );
            List<TasVisitRecomendationCE> list = ObjContext.Translate<TasVisitRecomendationCE>(reader).ToList();
            return list;
        }
        public List<TasVisitProductApplicationCE> TasVisitProductApplication_L(TasVisitPerformedApplication dr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitProductApplication_L"
                , SqlHelper.SqlParameter("@PapID", dr.PapID)
                );
            var list = ObjContext.Translate<TasVisitProductApplicationCE>(reader).ToList();
            return list;
        }
        public List<TasVisitInstallationEvaluationCE> TasVisitInstallationEvaluation_L(TasVisit dr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitInstallationEvaluation_L"
                , SqlHelper.SqlParameter("@VstID", dr.VstID)
                );
            var list = ObjContext.Translate<TasVisitInstallationEvaluationCE>(reader).ToList();
            return list;
        }
        public TasVisitCE TasVisitgetInfoVisitFarmLot(TasVisitCE vs)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisitgetInfoVisitFarmLot"
                , SqlHelper.SqlParameter("@FltID", vs.FltID)
                , SqlHelper.SqlParameter("@VstDate", vs.VstDate)
                );
            var obj = ObjContext.Translate<TasVisitCE>(reader).FirstOrDefault();
            return obj;
        }
        public List<TasQueryLoteCE> TasQueryLoteV(int FarmLot)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasFarmLotQueryData_List"
                , SqlHelper.SqlParameter("@FarmLot", FarmLot)
                );
            List<TasQueryLoteCE> list = ObjContext.Translate<TasQueryLoteCE>(reader).ToList();
            return list;
        }
        public List<TasGenPersonAdressQueryCE> TasGenPersonAdressQuery(int NtpID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasGenPersonAdrresQueryCV_List"
                , SqlHelper.SqlParameter("@NtpID", NtpID)
                );
            List<TasGenPersonAdressQueryCE> list = ObjContext.Translate<TasGenPersonAdressQueryCE>(reader).ToList();
            return list;
        }

        public List<TasListSuppliesNAllowXVisitCE> TasListSuppliesNAllowXVisit_List(int tvID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasListSuppliesNAllowXVisit_List"
                , SqlHelper.SqlParameter("@tvID", tvID)
                );
            List<TasListSuppliesNAllowXVisitCE> list = ObjContext.Translate<TasListSuppliesNAllowXVisitCE>(reader).ToList();
            return list;
        }

        public List<TasTechnicalVisitCE> TasTechnicalVisitByNtpIDByDate(TasTechnicalVisitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasTechnicalVisit_ByNtpIDByDate"
                , SqlHelper.SqlParameter("TvDateBegin", obj.TvDate)
                , SqlHelper.SqlParameter("TvDateEnd", obj.TvDate)
               , SqlHelper.SqlParameter("TypeVisit", obj.TypeVisit)
                , SqlHelper.SqlParameter("TvSupervisorPrsID", obj.TvSupervisorPrsID)
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                , SqlHelper.SqlParameter("TypeElaboration", obj.TypeElaboration)
            );

            List<TasTechnicalVisitCE> list = ObjContext.Translate<TasTechnicalVisitCE>(reader).ToList();
            return list;
        }

        public List<TasVisitPerformedActivitiesHistoricalReportCE> TasVisitPerformedActivitiesHistoricalReport(int FltID,int CmaID)
        {

            var reader = SqlHelper.ExecuteDataReader(this
               , "TasVisitPerformedActivities_HistoricalReport"
               , SqlHelper.SqlParameter("FltID", FltID)
               , SqlHelper.SqlParameter("CmaID", CmaID)
               );
            List<TasVisitPerformedActivitiesHistoricalReportCE> list = ObjContext.Translate<TasVisitPerformedActivitiesHistoricalReportCE>(reader).ToList();
            return list;
        }

        public List<TasVisitPhytosanitaryEvaluationHistoricalReportCE> TasVisitPhytosanitaryEvaluationHistoricalReport(int FltID, int CmaID)
        {

            var reader = SqlHelper.ExecuteDataReader(this
               , "TasVisitPhytosanitaryEvaluation_HistoricalReport"
               , SqlHelper.SqlParameter("FltID", FltID)
               , SqlHelper.SqlParameter("CmaID", CmaID)
               );
            List<TasVisitPhytosanitaryEvaluationHistoricalReportCE> list = ObjContext.Translate<TasVisitPhytosanitaryEvaluationHistoricalReportCE>(reader).ToList();
            return list;
        }


        public List<TasVisitRecomendationHistoricalReportCE> TasVisitRecomendationHistoricalReport(int FltID, int CmaID)
        {

            var reader = SqlHelper.ExecuteDataReader(this
               , "TasVisitRecomendation_HistoricalReport"
               , SqlHelper.SqlParameter("FltID", FltID)
               , SqlHelper.SqlParameter("CmaID", CmaID)
               );
            List<TasVisitRecomendationHistoricalReportCE> list = ObjContext.Translate<TasVisitRecomendationHistoricalReportCE>(reader).ToList();
            return list;
        }


        #region reporte tecnico

        public TasTechnicalVisitCE TasTechnicalSummaryReportAll(TasVisitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                   , "TAS_RPT_TECHNICAL_SUMMARY_REPORT_ALL"
                    , SqlHelper.SqlParameter("CmaID", obj.CmaID)
                    , SqlHelper.SqlParameter("FltID", obj.FltID)
               );

            var item = ObjContext.Translate<TasTechnicalVisitCE>(reader).FirstOrDefault();
            reader.NextResult();

            if (item == null)
            {
                item = new TasTechnicalVisitCE();
            }

            item.InstallationEvaluation = ObjContext.Translate<TasVisitInstallationEvaluationCE>(reader).ToList();
            reader.NextResult();

            item.PerformedActivities = ObjContext.Translate<TasVisitPerformedActivitiesCE>(reader).ToList();
            reader.NextResult();

            item.PhytosanitaryEvaluation = ObjContext.Translate<TasVisitPerformedApplicationCE>(reader).ToList();
            reader.NextResult();

            item.VisitActivityCultural = ObjContext.Translate<TasVisitActivityCulturalCE>(reader).ToList();
            reader.NextResult();

            item.VisitRecomendation = ObjContext.Translate<TasVisitRecomendationCE>(reader).ToList();

            return item;
        }

        public TasPdfTechnicalSummaryCE TAS_RPT_TECHNICAL_SUMMARY_REPORT(TasVisitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                   , "TAS_RPT_TECHNICAL_SUMMARY_REPORT"
                    , SqlHelper.SqlParameter("CmaID", obj.CmaID)
                    , SqlHelper.SqlParameter("FltID", obj.FltID)
               );

            TasPdfTechnicalSummaryCE list = ObjContext.Translate<TasPdfTechnicalSummaryCE>(reader).FirstOrDefault();

            return list;
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_FACILITY_EVALUATION(TasVisitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                   , "TAS_RPT_TECHNICAL_SUMMARY_REPORT_FACILITY_EVALUATION"
                    , SqlHelper.SqlParameter("BeginDate", obj.VstDate)
                    , SqlHelper.SqlParameter("FltID", obj.FltID)
               );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PERFORMED_ACTIVITIES(TasVisitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                   , "TAS_RPT_TECHNICAL_SUMMARY_REPORT_PERFORMED_ACTIVITIES"
                    , SqlHelper.SqlParameter("BeginDate", obj.VstDate)
                    , SqlHelper.SqlParameter("FltID", obj.FltID)
               );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_APPLICATIONS(TasVisitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                   , "TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_APPLICATIONS"
                    , SqlHelper.SqlParameter("BeginDate", obj.VstDate)
                    , SqlHelper.SqlParameter("FltID", obj.FltID)
               );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_ACTIVITY(TasVisitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                   , "TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_ACTIVITY"
                    , SqlHelper.SqlParameter("BeginDate", obj.VstDate)
                    , SqlHelper.SqlParameter("FltID", obj.FltID)
               );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_APP(TasVisitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                   , "TAS_RPT_TECHNICAL_SUMMARY_REPORT_RECOMMENDED_APP"
                    , SqlHelper.SqlParameter("BeginDate", obj.VstDate)
                    , SqlHelper.SqlParameter("FltID", obj.FltID)
               );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHENOLOGICAL_GRAPH(TasVisitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                   , "TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHENOLOGICAL_GRAPH"
                    , SqlHelper.SqlParameter("CmaID", obj.CmaID)
                    , SqlHelper.SqlParameter("FltID", obj.FltID)
               );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_EVALUATION_GRAPH(TasVisitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                   , "TAS_RPT_TECHNICAL_SUMMARY_REPORT_PHYTOSANITARY_EVALUATION_GRAPH"
                    , SqlHelper.SqlParameter("BeginDate", obj.VstDate)
                    , SqlHelper.SqlParameter("FltID", obj.FltID)
               );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #endregion

        public TasVisitCE TasVisit_L(int VstID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasVisit_L"
                , SqlHelper.SqlParameter("VstID", VstID)
                );
            var obj = ObjContext.Translate<TasVisitCE>(reader).FirstOrDefault();
            return obj;
        }

        public DataTableAdapter TasVisitsToProducers_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<TasVisitsToProducersFilter>();
            using (var reader = SqlHelper.ExecuteDataReader(
                this,
                "TasVisitsToProducers_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText),
                SqlHelper.SqlParameter("IsLevelAdmin", dt.IsLevelAdmin),
                SqlHelper.SqlParameter("UsrID", filter.UsrID),
                SqlHelper.SqlParameter("BeginDate", filter.BeginDate),
                SqlHelper.SqlParameter("EndDate", filter.EndDate)
            ))
            {
                // 1) Total rows
                int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

                // 2) Lista principal
                reader.NextResult();
                var rows = ObjContext.Translate<TasVisitsToProducersCE>(reader).ToList();

                // Asegúrate que tu CE tenga estas propiedades (listas):
                // public List<TasNegotiationCompanies> TasNegotiationCompanies { get; set; }
                // public List<TasSunshineAdvantages> TasSunshineAdvantages { get; set; }
                // public List<TasOpportunitiesForImprovement> TasOpportunitiesForImprovement { get; set; }

                // Inicializa colecciones y arma diccionario por VtpID
                var map = new Dictionary<int, TasVisitsToProducersCE>();
                foreach (var r in rows)
                {
                    if (r.TasNegotiationCompanies == null)
                        r.TasNegotiationCompanies = new List<TasNegotiationCompanies>();

                    if (r.TasSunshineAdvantages == null)
                        r.TasSunshineAdvantages = new List<TasSunshineAdvantages>();

                    if (r.TasOpportunitiesForImprovement == null)
                        r.TasOpportunitiesForImprovement = new List<TasOpportunitiesForImprovement>();

                    map[r.VtpID] = r;
                }

                // 3) Companies
                reader.NextResult();
                var companies = ObjContext.Translate<TasNegotiationCompanies>(reader);
                foreach (var c in companies)
                {
                    if (c != null && map.TryGetValue(c.VtpID, out var parent))
                        parent.TasNegotiationCompanies.Add(c);
                }

                // 4) SunshineAdvantages
                reader.NextResult();
                var advantages = ObjContext.Translate<TasSunshineAdvantages>(reader);
                foreach (var s in advantages)
                {
                    if (s != null && map.TryGetValue(s.VtpID, out var parent))
                        parent.TasSunshineAdvantages.Add(s);
                }

                // 5) OpportunitiesForImprovement
                reader.NextResult();
                var opps = ObjContext.Translate<TasOpportunitiesForImprovement>(reader);
                foreach (var o in opps)
                {
                    if (o != null && map.TryGetValue(o.VtpID, out var parent))
                        parent.TasOpportunitiesForImprovement.Add(o);
                }

                // 6) Resultado para DataTables
                return new DataTableAdapter(dt.draw, rows, rt);
            }
        }

        #region PDF Leyner
        public TasVisitCE TasVisit_ById(TasVisitCE flt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "TasVisit_ById"
               , SqlHelper.SqlParameter("VstID", flt.VstID)
           //, SqlHelper.SqlParameter("UsrID", flt.UsrID)
           );
            //Visit
            TasVisitCE r;
            r = ObjContext.Translate<TasVisitCE>(reader).FirstOrDefault();

            //TasVisitRecomendationObs
            reader.NextResult();
            if (r != null)
            {
                r.TasVisitRecomendationObs = ObjContext.Translate<TasVisitRecomendationObsCE>(reader).ToList();
            }

            //TasVisitActivityCultural
            reader.NextResult();
            if (r != null)
            {
                r.TasVisitActivityCulturals = ObjContext.Translate<TasVisitActivityCulturalCE>(reader).ToList();
            }

            //TasVisitRecomendationHead
            reader.NextResult();
            if (r != null)
            {
                r.TasVisitRecomendationHeads = ObjContext.Translate<TasVisitRecomendationHeadCE>(reader).ToList();
            }
            return r;
        }
        #endregion
    }
}
