using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Security.Domain;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        #region Verificar si el requerimiento esta cargado en salida de mercancia
        public int LgsRequirement_VerifyWareExit(LgsRequirementCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "LgsRequirement_VerifyWareExit"
                    , SqlHelper.SqlParameter("ReqID", obj.ReqID)
                );

            int r = ObjContext.Translate<int>(reader).FirstOrDefault();

            return r;
        }
        #endregion

        #region Obtener los bienes y servicios
        public List<LgsGoodServiceCE> LgsGoodService_List()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsGoodService_List"
                );

            return ObjContext.Translate<LgsGoodServiceCE>(reader).ToList();
        }
        #endregion

        public DataTableAdapter LgsRequirement_P(DataTableRequest dr)
        {
            LgsRequirementCE obj = dr.GetFilter<LgsRequirementCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirement_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
               , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
               , SqlHelper.SqlParameter("EndDate", obj.EndDate)
               , SqlHelper.SqlParameter("AreID", obj.AreID)
                  , SqlHelper.SqlParameter("TypeRequirement", obj.TypeRequirement)
                  , SqlHelper.SqlParameter("ReqStatus", obj.ReqStatus)
                    , SqlHelper.SqlParameter("CmpID", obj.CmpID)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsRequirementCE>(reader).ToList(), rt);

            return da;
        }
        public DataTableAdapter LgsRequirement_PH(DataTableRequest dr)
        {
            LgsRequirementCE obj = dr.GetFilter<LgsRequirementCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirement_Ph"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
               , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
               , SqlHelper.SqlParameter("EndDate", obj.EndDate)
               , SqlHelper.SqlParameter("AreID", obj.AreID)
                  , SqlHelper.SqlParameter("TypeRequirement", obj.TypeRequirement)
                  , SqlHelper.SqlParameter("ReqStatus", obj.ReqStatus)
                    , SqlHelper.SqlParameter("CmpID", obj.CmpID)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsRequirementCE>(reader).ToList(), rt);

            return da;
        }
        public DataTableAdapter LgsRequirement_Pending_P(DataTableRequest dr)
        {
            LgsRequirementCE obj = dr.GetFilter<LgsRequirementCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirement_Pending_P"
               , SqlHelper.SqlParameter("Length", dr.length)
               , SqlHelper.SqlParameter("Start", dr.start)
               , SqlHelper.SqlParameter("Column", dr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dr.orderDir)
               , SqlHelper.SqlParameter("Search", dr.searchText)
               , SqlHelper.SqlParameter("AreID", obj.AreID)
                  , SqlHelper.SqlParameter("TypeRequirement", obj.TypeRequirement)
                  , SqlHelper.SqlParameter("ReqStatus", obj.ReqStatus)
                    , SqlHelper.SqlParameter("CmpID", obj.CmpID)
                      , SqlHelper.SqlParameter("PstID", obj.PstID)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<LgsRequirementCE>(reader).ToList(), rt);

            return da;
        }
        public LgsRequirementCE Lgs_Requirement_ByID(LgsRequirementCE dr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirement_S"
               , SqlHelper.SqlParameter("ReqID", dr.ReqID)
               , SqlHelper.SqlParameter("ReqDocumentNumber", dr.ReqDocumentNumber)
           );
            //REQUERIMIENTO
            LgsRequirementCE r;
            r = ObjContext.Translate<LgsRequirementCE>(reader).FirstOrDefault();
            //DETALLE
            reader.NextResult();
            if (r != null)
            {
                r.Detail = ObjContext.Translate<LgsRequirementDetailCE>(reader).ToList();
            }

            //APROBACION PENDIENTE
            reader.NextResult();
            r.Transaction = ObjContext.Translate<SecApprovalTransactionCE>(reader).FirstOrDefault();

            if (r.Transaction != null)
            {
                //USUARIOS DE APROBACION
                reader.NextResult();
                r.Transaction.UsersApproved = ObjContext.Translate<SecUserCE>(reader).ToList();
            }

            return r;
        }


        public List<ConceptServiceCE> LgsServiceConcept_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsConceptService_L"
           );



            return ObjContext.Translate<ConceptServiceCE>(reader).ToList();

        }
        public List<ConceptServiceAccountCE> LgsAccountConcept_L(string ConName)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsConceptServiceAccount_L"
                  , SqlHelper.SqlParameter("ConName", ConName)
           );

            return ObjContext.Translate<ConceptServiceAccountCE>(reader).ToList();
        }
        public DataTable LgsRequirementCEReportReceive(LgsRequirementCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirementCE_Report"
               , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                , SqlHelper.SqlParameter("EndDate ", obj.EndDate)
                 , SqlHelper.SqlParameter("AreID", obj.AreID)
               , SqlHelper.SqlParameter("TypeRequirement", obj.TypeRequirement)
               , SqlHelper.SqlParameter("ReqStatus", obj.ReqStatus)
               , SqlHelper.SqlParameter("CmpID", obj.CmpID)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable LgsRequirementDetail_R(LgsRequirementCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsRequirementDetail_R"
               , SqlHelper.SqlParameter("TypeRequirement", obj.TypeRequirement)
                , SqlHelper.SqlParameter("AreID ", obj.AreID)
                 , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
               , SqlHelper.SqlParameter("EndDate", obj.EndDate)
               , SqlHelper.SqlParameter("ItmsGrpCod", obj.ItmsGrpCod)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        #region Validar cuando el pedido que hace debe ser de la cantidad que ha solicitado
        public LgsRequirementDetailCE LgsRequirement_ValidateQuantityByPurchase(LgsRequirementCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "LgsRequirement_ValidateQuantityByPurchase"
                    , SqlHelper.SqlParameter("UsrID", obj.UsrID)
                    , SqlHelper.SqlParameter("ReqID", obj.ReqID)
                    , SqlHelper.SqlParameter("CceID", obj.CceID)
                    , SqlHelper.SqlParameter("BslID", obj.BslID)
                    , SqlHelper.SqlParameter("ArtCode", obj.ArtCode)
                    , SqlHelper.SqlParameter("DerID", obj.DerID)
                );

            return ObjContext.Translate<LgsRequirementDetailCE>(reader).FirstOrDefault();
        }
        #endregion


        #region Traer todos los requerimiento que ya llegaron a almacen y que aún no han sido atendidos
        public List<LgsRequirementBlockCE> LgsRequirement_RequirementPurchaseByUser(LgsRequirementBlockCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "LgsRequirementDetail_RequirementPurchaseByUser"
                    , SqlHelper.SqlParameter("UsrID", obj.UsrID)
                //, SqlHelper.SqlParameter("CceID", obj.CceID)
                //, SqlHelper.SqlParameter("BslID", obj.BslID)
                //, SqlHelper.SqlParameter("ArtCode", obj.ArtCode)
                );

            List<LgsRequirementBlockCE> list = new List<LgsRequirementBlockCE>();

            list = ObjContext.Translate<LgsRequirementBlockCE>(reader).ToList();

            //foreach (LgsRequirementCE item in list)
            //{
            //    var reader2 = SqlHelper.ExecuteDataReader(this
            //       , "LgsRequirementDetail_ByRequirement"
            //       , SqlHelper.SqlParameter("ReqID", item.ReqID)
            //    );

            //    item.Detail = ObjContext.Translate<LgsRequirementDetailCE>(reader2).ToList();
            //}

            return list;
        }
        #endregion

        public List<LgsExitSealsCE> Lgs_Requirement_SealCodeByDerID(int? DerID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "Lgs_Requirement_SealCodeByDerID"
                    , SqlHelper.SqlParameter("DerID", DerID)
                );

            return ObjContext.Translate<LgsExitSealsCE>(reader).ToList();
        }
    }
}
