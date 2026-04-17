using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region Numeration
        public List<GenGenericTypeCE> GenGenericTypeByTablesNoNumeration()
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "GenGenericTypeCE_TablesNoNumeration");

            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        #endregion

        #region company
        public List<GenGenericTypeCE> GenCompanyComponent(int SisID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_CompanyComponent"
                 , SqlHelper.SqlParameter("SisID", SisID)
            );

            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;
        }
        public List<GenGenericTypeCE> GenCompanySystem(int SitID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_CompanySystem"
                 , SqlHelper.SqlParameter("SitID", SitID)
            );

            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;
        }
        public List<GenGenericTypeCE> GenCompanySituation()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_CompanySituation"

            );

            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;
        }
        #endregion


        #region area -contro de costo - linea de negocio-cargo-campaña - Projects
        public List<GenGenericTypeCE> GenProjects()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_Project"
            );

            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;
        }
        public List<GenGenericTypeCE> GenCampaigns()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_Campaigns"
            );

            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;
        }
        public List<GenGenericTypeCE> GenCampaignsSe()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_CampaignsSe"
            );

            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;
        }
        public List<GenGenericTypeCE> GenCampaignsArea(byte TypeArea, byte TypeCultive)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_CampaignsArea"
                , SqlHelper.SqlParameter("TypeArea", TypeArea)
                , SqlHelper.SqlParameter("TypeCultive", TypeCultive)
            );

            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;
        }
        public List<GenGenericTypeCE> GenSearchPosition(string search, int AreID)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_Position"
                , SqlHelper.SqlParameter("GenDescription", search)
                , SqlHelper.SqlParameter("AreID", AreID)
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public List<GenGenericTypeCE> GenSearchBusinessLine(GenGenericTypeFilterCE filter)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_BusinessLine"
                , SqlHelper.SqlParameter("GenDescription", filter.GenDescription)
                  , SqlHelper.SqlParameter("CceID", filter.CceID)
                  , SqlHelper.SqlParameter("RequestID", filter.RequestID)
                  , SqlHelper.SqlParameter("AllLine", filter.AllLine)
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public List<GenGenericTypeCE> GenSearchArea(byte TypeArea, string search)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_Area"
                , SqlHelper.SqlParameter("GenDescription", search)
                  , SqlHelper.SqlParameter("TypeArea", TypeArea)
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public List<GenGenericTypeCE> GenAreaScire(string search)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_AreaScire"
                , SqlHelper.SqlParameter("GenDescription", search)
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public List<GenGenericTypeCE> GenSearchCenterCost(string search, byte TypeCost)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_CenterCost"
                , SqlHelper.SqlParameter("GenDescription", search)
                 , SqlHelper.SqlParameter("TypeCost", TypeCost)
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public List<GenGenericTypeCE> GenPropertySettings(string search)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_PropertySettings"
                , SqlHelper.SqlParameter("GenDescription", search)
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public List<GenGenericTypeCE> GenPropertySettingsTables()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericTypeCE_TablesNoPropertySettings"
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public List<GenGenericTypeCE> GenPropertySettingsParameters(string search)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericTypeCE_ValueNoPropertySettings"
                , SqlHelper.SqlParameter("GenDescription", search)
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        #endregion

        #region         ZONES
        public List<GenGenericTypeCE> GenZones()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_Zone"
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }

        #endregion

        #region nacionalidad
        public List<GenGenericTypeCE> GenNationality()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_Nationality"
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public List<GenGenericTypeCE> GenDepartment()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_Department"
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public List<GenGenericTypeCE> GenProvince(string DepartmentUbigeo, string SearchText)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_Province"
                , SqlHelper.SqlParameter("DepartmentUbigeo", DepartmentUbigeo)
                , SqlHelper.SqlParameter("SearchText", SearchText)
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public List<GenGenericTypeCE> GenDistrict(string ProvinceUbigeo, string SearchText)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_District"
                , SqlHelper.SqlParameter("ProvinceUbigeo", ProvinceUbigeo)
                , SqlHelper.SqlParameter("SearchText", SearchText)
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        #endregion

        #region grupo articulos
        public List<GenGenericTypeCE> GenGenericType_ArticlesGroup()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_ArticlesGroup"
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        //ingrid rubro articulo
        public List<GenGenericTypeCE> GenGenericType_ArticlesItems()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericType_ArticlesItem"
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        //fin ingrid rubro articulo
        #endregion
        public List<GenGenericTypeCE> GenLocation(string search, bool isPrimary)
        {
            string storeprocedure = null;
            if (isPrimary)
                storeprocedure = "GenGenericTypeLocation_01";
            else
                storeprocedure = "GenGenericTypeLocation_02";

            var reader = SqlHelper.ExecuteDataReader(this
            , storeprocedure
            , SqlHelper.SqlParameter("GenDescription", search)
        );

            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public List<GenGenericTypeCE> GenTransaction(string search)
        {
            string storeprocedure = "GenGenericTypeCE_Transaction";


            var reader = SqlHelper.ExecuteDataReader(this
            , storeprocedure
            , SqlHelper.SqlParameter("GenDescription", search)
        );

            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }

        public List<GenGenericTypeCE> GenAssignedProject(int TkpID, string search)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericAssigned_Project"
                , SqlHelper.SqlParameter("GenDescription", search)
                  , SqlHelper.SqlParameter("TkpID", TkpID)
            );
            List<GenGenericTypeCE> list = ObjContext.Translate<GenGenericTypeCE>(reader).ToList();
            return list;

        }
        public GenCampaignDatesCE GenCampaignDates(int CmpID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenCampaignDates"
                , SqlHelper.SqlParameter("CmpID", CmpID)
            );

            return ObjContext.Translate<GenCampaignDatesCE>(reader).FirstOrDefault();

        }



    }
}
