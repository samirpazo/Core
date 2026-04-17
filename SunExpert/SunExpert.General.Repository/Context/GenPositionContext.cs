using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region Listar observaciondes por puesto
        public List<GenPositionObservationCE> GenPositionObservation_L(GenPositionObservationFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenPositionObservation_L"
                    , SqlHelper.SqlParameter("TypeObservation", filter.TypeObservation)
                    , SqlHelper.SqlParameter("PstID", filter.PstID)
                );

            List<GenPositionObservationCE> list = ObjContext.Translate<GenPositionObservationCE>(reader).ToList();
            return list;
        }

        public List<GenPositionFunctionRecordCE> GenPositionObservation_L_R(GenPositionFunctionRecordCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenPositionObservation_L_R"
                    , SqlHelper.SqlParameter("PstID", filter.PstID)
                    , SqlHelper.SqlParameter("PfnID", filter.PfnID)
                );

            List<GenPositionFunctionRecordCE> list = ObjContext.Translate<GenPositionFunctionRecordCE>(reader).ToList();
            return list;
        }

        public List<GenPositionReportRecordCE> GenPositionreport_L_R(GenPositionReportRecordCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenPositionreport_L_R"
                    , SqlHelper.SqlParameter("PstID", filter.PstID)
                    , SqlHelper.SqlParameter("RppID", filter.RppID)
                );

            List<GenPositionReportRecordCE> list = ObjContext.Translate<GenPositionReportRecordCE>(reader).ToList();
            return list;
        }

        public List<GenPositionIndicatorRecordCE> GenPositionIndicator_L_R(GenPositionIndicatorRecordCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenPositionIndicator_L_R"
                    , SqlHelper.SqlParameter("PstID", filter.PstID)
                    , SqlHelper.SqlParameter("IndID", filter.IndID)
                );

            List<GenPositionIndicatorRecordCE> list = ObjContext.Translate<GenPositionIndicatorRecordCE>(reader).ToList();
            return list;
        }

        public List<GenPositionProfileRecordCE> GenPositionProfile_L_R(GenPositionProfileRecordCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenPositionProfileRecord_L_R"
                    , SqlHelper.SqlParameter("PstID", filter.PstID)
                    , SqlHelper.SqlParameter("PprID", filter.PprID)
                );

            List<GenPositionProfileRecordCE> list = ObjContext.Translate<GenPositionProfileRecordCE>(reader).ToList();
            return list;
        }
        #endregion

        #region GenPosition
        public List<GenLaborRegimeCE> GenLaborRegimeList()
        {
            var reader = SqlHelper.ExecuteDataReader(this
             , "GenLaborRegime_List"
         );
            List<GenLaborRegimeCE> list = ObjContext.Translate<GenLaborRegimeCE>(reader).ToList();
            return list;
        }
        public DataTableAdapter GenPositionByPagination(DataTableRequest dt)
        {
            GenPositionCE filter = dt.GetFilter<GenPositionCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPositionCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("search", dt.searchText)
                , SqlHelper.SqlParameter("PstIsPermanent", filter.PstIsPermanent)
                , SqlHelper.SqlParameter("PstStatus", filter.PstStatus)
                , SqlHelper.SqlParameter("PstIsBascCritic", filter.PstIsBascCritic)
                , SqlHelper.SqlParameter("PstObservation", filter.PstObservation)
                , SqlHelper.SqlParameter("AreID", filter.AreID)
                , SqlHelper.SqlParameter("UsrID", filter.UsrID)
                , SqlHelper.SqlParameter("IsAdmin", filter.IsAdmin)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenPositionCE> list = ObjContext.Translate<GenPositionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public GenPositionCriticCE GenPositionByID(int PstID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "GenPositionByID"
              , SqlHelper.SqlParameter("PstID", PstID)
          );

            GenPositionCriticCE obj = ObjContext.Translate<GenPositionCriticCE>(reader).FirstOrDefault();

            return obj;
        }
        public GenPositionCE GenPositionRecord(int PstID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "GenPositionCE_Record"
              , SqlHelper.SqlParameter("PstID", PstID)
          );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            GenPositionCE obj = ObjContext.Translate<GenPositionCE>(reader).FirstOrDefault();

            return obj;
        }
        public List<GenPositionCE> GenPositionsOrganization(byte TypePosition)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPosition_List_Organization"
                , SqlHelper.SqlParameter("TypeSituation", TypePosition)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenPositionCE> list = ObjContext.Translate<GenPositionCE>(reader).ToList();

            return list;
        }
        public GenPositionCE GenPositionReport(GenPositionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPosition_Report"
                , SqlHelper.SqlParameter("PstID", obj.PstID)
            );
            GenPositionCE positionCE = ObjContext.Translate<GenPositionCE>(reader).FirstOrDefault();
            reader.NextResult();
            positionCE.ReportsList = ObjContext.Translate<GenPositionReportCE>(reader).ToList();
            reader.NextResult();
            positionCE.FunctionsList = ObjContext.Translate<GenPositionFunctionCE>(reader).ToList();
            reader.NextResult();
            positionCE.AcademicTrainingList = ObjContext.Translate<GenPositionProfileCE>(reader).ToList();
            reader.NextResult();
            positionCE.ComplementaryList = ObjContext.Translate<GenPositionProfileCE>(reader).ToList();
            reader.NextResult();
            positionCE.CompetitionsList = ObjContext.Translate<GenPositionProfileCE>(reader).ToList();
            reader.NextResult();
            positionCE.ExperienceList = ObjContext.Translate<GenPositionProfileCE>(reader).ToList();
            reader.NextResult();
            positionCE.IndicatorsList = ObjContext.Translate<GenPositionIndicatorCE>(reader).ToList();
            return positionCE;
        }
        public GenPositionCE GenPositionParent(GenPositionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPosition_Parent"
                , SqlHelper.SqlParameter("PstID", obj.PstID)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            GenPositionCE list = ObjContext.Translate<GenPositionCE>(reader).FirstOrDefault();
            return list;
        }
        public List<GenPositionReportCE> GenPositionReports(GenPosition obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPositionReport_List"
                , SqlHelper.SqlParameter("PstID", obj.PstID)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<GenPositionReportCE> list = ObjContext.Translate<GenPositionReportCE>(reader).ToList();
            return list;
        }
        #endregion

        #region Function
        public DataTableAdapter GenPositionFunctionByPagination(DataTableRequest dt)
        {
            GenPositionObservationFilter filter = dt.GetFilter<GenPositionObservationFilter>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPositionFunctionCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("PstID", filter.PstID)
                , SqlHelper.SqlParameter("IsPrincipal", 0)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<GenPositionFunctionCE> list = ObjContext.Translate<GenPositionFunctionCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<GenPositionFunctionCE> GenPositionFunctionsPrincipal(GenPosition obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPositionFunction_List"
                , SqlHelper.SqlParameter("PstID", obj.PstID)
                , SqlHelper.SqlParameter("IsPrincipal", 1)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<GenPositionFunctionCE> list = ObjContext.Translate<GenPositionFunctionCE>(reader).ToList();
            return list;
        }
        #endregion

        #region Profile        
        public DataTableAdapter GenPositionProfileByPagination(DataTableRequest dt, GenPosition obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "GenPositionProfileCE_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("PstID", obj.PstID)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenPositionFunctionCE> list = ObjContext.Translate<GenPositionFunctionCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<GenPositionProfileCE> GenPositionProfilesDetail(GenPosition obj, int group)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "GenPositionProfileCE_P"
                , SqlHelper.SqlParameter("PstID", obj.PstID)
               , SqlHelper.SqlParameter("GroupID", group)
           );

            //  int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            //  reader.NextResult();

            List<GenPositionProfileCE> list = ObjContext.Translate<GenPositionProfileCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Report
        public DataTableAdapter GenPositionReportByPagination(DataTableRequest dt, GenPosition obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "GenPositionReportCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("PstID", obj.PstID)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenPositionReportCE> list = ObjContext.Translate<GenPositionReportCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public DataTable GenPositionsReportExport(GenPositionCE obj)
        {
            DataTable dt = SqlHelper.ExecuteToDateTable(this
               , "GenPositionCritic_DataTable"
               , SqlHelper.SqlParameter("TypeLevel", obj.TypeLevel)
               , SqlHelper.SqlParameter("TypePayroll", obj.TypePayroll)
               , SqlHelper.SqlParameter("TypeCritic", obj.TypeCritic)
               , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
               , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
           );
            return dt;
        }
        #endregion
        #region Working Condition
        public DataTableAdapter GenPositionWorkingConditionByPagination(DataTableRequest dt, GenPosition obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
            , "GenPositionWorkingConditionCE_P"
              , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
             , SqlHelper.SqlParameter("PstID", obj.PstID)
        );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenPositionWorkingConditionCE> list = ObjContext.Translate<GenPositionWorkingConditionCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
        #region GenPositionBackground
        public DataTableAdapter GenPositionBackgroundByPagination(DataTableRequest dt, GenPosition obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "GenPositionBackgroundCE_List"
               , SqlHelper.SqlParameter("PstID", obj.PstID)
           );

            //   int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            // reader.NextResult();

            List<GenPositionBackgroundCE> list = ObjContext.Translate<GenPositionBackgroundCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, 1);
            return dta;
        }
        #endregion
        #region GenpOsitionIndicator
        public DataTableAdapter GenPositionIndicatorP(DataTableRequest dt)
        {
            GenPositionObservationFilter filter = dt.GetFilter<GenPositionObservationFilter>();
            var reader = SqlHelper.ExecuteDataReader(this
            , "GenPositionIndicator_P"
              , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
             , SqlHelper.SqlParameter("PstID", filter.PstID)
        );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenPositionIndicatorCE> list = ObjContext.Translate<GenPositionIndicatorCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
        #region GenPosition Export
        public DataTable GenPositionsExport()
        {
            DataTable dt = SqlHelper.ExecuteToDateTable(this
               , "GenPosition_DataTable"
           );
            return dt;
        }
        #endregion

        #region GenPosition_SaveMassive
        public DataTable GenPosition_SaveMassive(GenPositionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPosition_SaveMassive"
                , SqlHelper.SqlParameter("PstID", obj.PstID)
                , SqlHelper.SqlParameter("PstScireID", obj.PstScireID)
                , SqlHelper.SqlParameter("PstCodeSunat", obj.PstCodeSunat)
                , SqlHelper.SqlParameter("PstName", obj.PstName)
                , SqlHelper.SqlParameter("PstAbbreviation", obj.PstAbbreviation)
                , SqlHelper.SqlParameter("TypePositionName", obj.TypePositionName)
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("PstParentID", obj.PstParentID)
                , SqlHelper.SqlParameter("PstIsBascCriticName", obj.PstIsBascCriticName)
                , SqlHelper.SqlParameter("PstIsBascCriticSSTName", obj.PstIsBascCriticSSTName)
                , SqlHelper.SqlParameter("PstIsPermanent", obj.PstIsPermanent)
                , SqlHelper.SqlParameter("PstMedical", obj.PstMedical)
                , SqlHelper.SqlParameter("LaborRegimeText", obj.LaborRegimeText)
                , SqlHelper.SqlParameter("StatusName", obj.StatusName)
                , SqlHelper.SqlParameter("OrgLevelValue", obj.OrgLevelValue)
                , SqlHelper.SqlParameter("HlvCode", obj.HlvCode)
                , SqlHelper.SqlParameter("PstIsAuditable", obj.PstIsAuditable)
                , SqlHelper.SqlParameter("PstIsConfidence", obj.PstIsConfidence)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
            );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #endregion

        #region GenPositionProfileCE_PO
        public GenPositionProfileAllCE GenPositionProfileCE_PO(int PstID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenPositionProfileCE_PO"
                    , SqlHelper.SqlParameter("PstID", PstID)
                );

            var result = new GenPositionProfileAllCE();

            // Result set 1: Min/Max
            result.MinMax = ObjContext.Translate<GenPositionProfileMinMaxCE>(reader).ToList();

            // Result set 2: Technical Skills
            reader.NextResult();
            result.TechnicalSkills = ObjContext.Translate<GenPositionProfileTechnicalSkillsCE>(reader).ToList();

            // Result set 3: Tools
            reader.NextResult();
            result.Tools = ObjContext.Translate<GenPositionProfileToolsCE>(reader).ToList();

            // Result set 4: Experience
            reader.NextResult();
            result.Experience = ObjContext.Translate<GenPositionProfileExperienceCE>(reader).ToList();

            return result;
        }
        #endregion

        #region GenPosition_StructureDetailByPstID
        public GenPositionCE GenPosition_StructureDetailByPstID(int PstID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPosition_StructureDetailByPstID"
                , SqlHelper.SqlParameter("PstID", PstID)
            );
            GenPositionCE positionCE = ObjContext.Translate<GenPositionCE>(reader).FirstOrDefault();
            reader.NextResult();
            positionCE.ListHierarchyLevel = ObjContext.Translate<GenPositionCE>(reader).ToList();
            return positionCE;
        }
        #endregion

        #region GenPosition_GetPositionDescriptionByPstID
        public GenPositionCE GenPosition_GetPositionDescriptionByPstID(int PstID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPosition_GetPositionDescriptionByPstID"
                , SqlHelper.SqlParameter("PstID", PstID)
            );
            GenPositionCE positionCE = ObjContext.Translate<GenPositionCE>(reader).FirstOrDefault();
            reader.NextResult();
            positionCE.ListResponsabilities = ObjContext.Translate<GenServiceResponsabilityCE>(reader).ToList();
            reader.NextResult();
            positionCE.FunctionsList = ObjContext.Translate<GenPositionFunctionCE>(reader).ToList();
            reader.NextResult();
            positionCE.ReportsList = ObjContext.Translate<GenPositionReportCE>(reader).ToList();
            reader.NextResult();
            positionCE.IndicatorsList = ObjContext.Translate<GenPositionIndicatorCE>(reader).ToList();
            return positionCE;
        }
        #endregion

        #region GenPosition_PrintPackage
        public GenPositionPrintPackageCE GenPosition_PrintPackage(int ReqID, int PstID, string printType)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPosition_PrintPackage_P"
                , SqlHelper.SqlParameter("ReqID", ReqID)
                , SqlHelper.SqlParameter("PstID", PstID)
                , SqlHelper.SqlParameter("PrintType", printType ?? "all")
            );

            var result = new GenPositionPrintPackageCE();
            string normalizedType = (printType ?? "all").Trim().ToLowerInvariant();
            bool includeStructure = normalizedType == "all" || normalizedType == "structure";
            bool includeRequirement = normalizedType == "all";
            bool includeApprovals = normalizedType == "all";
            bool includeProfile = normalizedType == "all" || normalizedType == "profile";
            bool includeDescription = normalizedType == "all" || normalizedType == "description";

            result.Structure = includeStructure
                ? (ObjContext.Translate<GenPositionCE>(reader).FirstOrDefault() ?? new GenPositionCE())
                : new GenPositionCE();

            if (reader.NextResult())
            {
                if (includeStructure)
                    result.Structure.ListHierarchyLevel = ReadGenPositionCEList(reader);
            }

            if (reader.NextResult())
            {
                if (includeRequirement)
                    result.Requirement = ObjContext.Translate<GenPositionPrintRequirementCE>(reader).FirstOrDefault() ?? new GenPositionPrintRequirementCE();
            }

            if (reader.NextResult())
            {
                if (includeApprovals)
                    result.Approvals = ObjContext.Translate<GenPositionPrintApprovalCE>(reader).ToList();
            }

            if (reader.NextResult())
            {
                if (includeProfile)
                    result.Profile.MinMax = ObjContext.Translate<GenPositionProfileMinMaxCE>(reader).ToList();
            }

            if (reader.NextResult())
            {
                if (includeProfile)
                    result.Profile.TechnicalSkills = ObjContext.Translate<GenPositionProfileTechnicalSkillsCE>(reader).ToList();
            }

            if (reader.NextResult())
            {
                if (includeProfile)
                    result.Profile.Tools = ObjContext.Translate<GenPositionProfileToolsCE>(reader).ToList();
            }

            if (reader.NextResult())
            {
                if (includeProfile)
                    result.Profile.Experience = ObjContext.Translate<GenPositionProfileExperienceCE>(reader).ToList();
            }

            if (reader.NextResult())
            {
                if (includeDescription)
                    result.Description = ReadGenPositionCEFirst(reader) ?? new GenPositionCE();
            }

            if (reader.NextResult())
            {
                if (includeDescription)
                    result.Description.ListResponsabilities = ObjContext.Translate<GenServiceResponsabilityCE>(reader).ToList();
            }

            if (reader.NextResult())
            {
                if (includeDescription)
                    result.Description.FunctionsList = ObjContext.Translate<GenPositionFunctionCE>(reader).ToList();
            }

            if (reader.NextResult())
            {
                if (includeDescription)
                    result.Description.ReportsList = ObjContext.Translate<GenPositionReportCE>(reader).ToList();
            }

            if (reader.NextResult())
            {
                if (includeDescription)
                    result.Description.IndicatorsList = ObjContext.Translate<GenPositionIndicatorCE>(reader).ToList();
            }

            return result;
        }

        private GenPositionCE ReadGenPositionCEFirst(System.Data.Common.DbDataReader reader)
        {
            if (reader.Read())
                return MapGenPositionCE(reader);
            return null;
        }

        private List<GenPositionCE> ReadGenPositionCEList(System.Data.Common.DbDataReader reader)
        {
            var list = new List<GenPositionCE>();
            while (reader.Read())
            {
                list.Add(MapGenPositionCE(reader));
            }
            return list;
        }

        private GenPositionCE MapGenPositionCE(System.Data.Common.DbDataReader reader)
        {
            var obj = new GenPositionCE();
            
            obj.PstID = GetNullableInt(reader, "PstID") ?? 0;
            obj.PstName = GetNullableString(reader, "PstName");
            obj.PstParentName = GetNullableString(reader, "PstParentName");
            obj.PstParentID = GetNullableInt(reader, "PstParentID");
            obj.DepartmentName = GetNullableString(reader, "DepartmentName");
            obj.AreName = GetNullableString(reader, "AreName");
            obj.SubAreName = GetNullableString(reader, "SubAreName");
            obj.OgrCode = GetNullableString(reader, "OgrCode");
            obj.OgrID = GetNullableInt(reader, "OgrID") ?? 0;
            obj.HlvCode = GetNullableString(reader, "HlvCode");
            obj.HlvID = GetNullableInt(reader, "HlvID") ?? 0;
            obj.LaborRegimeText = GetNullableString(reader, "LaborRegimeText");
            obj.PstIsConfidence = GetNullableBool(reader, "PstIsConfidence");
            obj.PstIsAuditable = GetNullableBool(reader, "PstIsAuditable");
            obj.PstObjective = GetNullableString(reader, "PstObjective");
            obj.Level = GetNullableInt(reader, "Level") ?? 0;
            obj.TypeHierarchicalLevel = (byte?)(GetNullableInt(reader, "TypeHierarchicalLevel"));
            obj.PstIsBascCritic = (byte?)(GetNullableInt(reader, "PstIsBascCritic"));
            obj.SecStatus = (byte)(GetNullableInt(reader, "SecStatus") ?? 0);

            return obj;
        }

        private int? GetNullableInt(System.Data.Common.DbDataReader reader, string fieldName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(fieldName);
                if (reader.IsDBNull(ordinal))
                    return null;
                return reader.GetInt32(ordinal);
            }
            catch { return null; }
        }

        private string GetNullableString(System.Data.Common.DbDataReader reader, string fieldName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(fieldName);
                if (reader.IsDBNull(ordinal))
                    return null;
                return reader.GetString(ordinal);
            }
            catch { return null; }
        }

        private bool? GetNullableBool(System.Data.Common.DbDataReader reader, string fieldName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(fieldName);
                if (reader.IsDBNull(ordinal))
                    return null;
                return reader.GetBoolean(ordinal);
            }
            catch { return null; }
        }
        #endregion
    }
}
