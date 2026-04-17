using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Logistics.Repository.Context;
using SunExpert.Logistics.RepositoryInterface.Repository;
using SunExpert.Security.Domain;

namespace SunExpert.Logistics.Repository.Repository
{

    public partial class LogisticsRepository : RepositoryDev, ILogisticsRepository
    {
        #region Variables
        protected LogisticsContext _DbContext;
        #endregion

        #region Constructor
        public LogisticsRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (LogisticsContext)context;
        }




        #endregion

        #region Obtener la lista de 
        public int LgsOrderPurchase_VerifyUserLogistic(int UsrCreateID)
        {
            return _DbContext.LgsOrderPurchase_VerifyUserLogistic(UsrCreateID);

        }
        #endregion

        #region Verificar si el requerimiento esta cargado en salida de mercancia
        public int LgsRequirement_VerifyWareExit(LgsRequirementCE obj)
        {
            return _DbContext.LgsRequirement_VerifyWareExit(obj);
        }
        #endregion

        #region Obtener los bienes y servicios
        public List<LgsGoodServiceCE> LgsGoodService_List()
        {
            return _DbContext.LgsGoodService_List();
        }
        #endregion

        #region actualizar dias desbloqueo
        public int LgsArticleSap_UpdateDayUnlock(LgsArticleCE obj)
        {
            return _DbContext.LgsArticleSap_UpdateDayUnlock(obj);
        }
        #endregion

        #region listado de artículos SAP
        public List<LgsArticleCE> LgsArticleSap_List(LgsArticleSapFilter fil)
        {
            return _DbContext.LgsArticleSap_List(fil);
        }
        #endregion

        #region LgsArticle
        public List<LgsArticleCategoryCE> Lgs_article_category_search(LgsArticleCategoryCE obj)
        {
            return _DbContext.Lgs_article_category_search(obj);
        }


        public DataTableAdapter LgsArticles_P(DataTableRequest dr)
        {
            return _DbContext.LgsArticles_P(dr);
        }
        public DataTableAdapter LgsArticlesInput_List(DataTableRequest dr)
        {
            return _DbContext.LgsArticlesInput_List(dr);

        }
        public DataTableAdapter LgsArticlesOutput_List(DataTableRequest dr)
        {
            return _DbContext.LgsArticlesOutput_List(dr);
        }
        public LgsArticleCE LgsArticleCE_Save(LgsArticleCE obj)
        {
            return _DbContext.LgsArticleCE_Save(obj);
        }
        public DataTable LgsArticleReport(DataTableRequest dr)
        {
            return _DbContext.LgsArticleReport(dr);
        }
        #endregion

        #region Requirement

        public LgsRequirementCE Lgs_Requirement_ByID(LgsRequirementCE dr)
        {
            return _DbContext.Lgs_Requirement_ByID(dr);
        }
        public DataTableAdapter LgsRequirement_P(DataTableRequest dr)
        {
            return _DbContext.LgsRequirement_P(dr);
        }
        public DataTableAdapter LgsRequirement_PH(DataTableRequest dr)
        {
            return _DbContext.LgsRequirement_PH(dr);
        }
        public DataTableAdapter LgsRequirement_Pending_P(DataTableRequest dr)
        {
            return _DbContext.LgsRequirement_Pending_P(dr);
        }
        public DataTableAdapter LgsRequirementDetail_Authorize(DataTableRequest dr)
        {
            return _DbContext.LgsRequirementDetail_Authorize(dr);
        }
        public DataTable LgsRequirementAuthorizeReport(LgsRequirementDetailCE dr)
        {
            return _DbContext.LgsRequirementAuthorizeReport(dr);
        }
        public List<LgsRequirementDetailCE> LgsRequirementDetail_ByReq(LgsRequirementCE req)
        {
            return _DbContext.LgsRequirementDetail_ByReq(req);
        }
        public DataTableAdapter LgsRequirementDetail_Pagination(DataTableRequest dr)
        {
            return _DbContext.LgsRequirementDetail_Pagination(dr);
        }
        public DataTable LgsRequirementCEReportReceive(LgsRequirementCE obj)
        {
            return _DbContext.LgsRequirementCEReportReceive(obj);
        }
        public DataTable LgsRequirementDetail_R(LgsRequirementCE obj)
        {
            return _DbContext.LgsRequirementDetail_R(obj);
        }
        #endregion
        #region LgsItemsGroupArticle
        public DataTableAdapter LgsItemsGroupArticle_P(DataTableRequest dr)
        {
            return _DbContext.LgsItemsGroupArticle_P(dr);
        }
        #endregion

        #region LgsOrderTraceability
        public List<LgsOrderTraceability> LgsOrderTraceability_List(string ArtCode)
        {
            return _DbContext.LgsOrderTraceability_List(ArtCode);
        }
        #endregion

        #region RequirementPermit
        public List<LgsRequirementPermitCE> LgsRequirementPermit_ByUser(LgsRequirementPermitCE obj)
        {
            return _DbContext.LgsRequirementPermit_ByUser(obj);
        }
        public List<SecUserCE> LgsRequirementPermit_ListUser(LgsRequirementPermitCE obj)
        {
            return _DbContext.LgsRequirementPermit_ListUser(obj);
        }
        public DataTableAdapter LgsRequirementPermit_P(DataTableRequest dr)
        {
            return _DbContext.LgsRequirementPermit_P(dr);
        }

        public void CopyallPermit(int usrID, string usrs, int update)
        {
            _DbContext.CopyallPermit(usrID, usrs, update);
        }

        public DataTableAdapter LgsUser_P(DataTableRequest dr)
        {
            return _DbContext.LgsUser_P(dr);
        }
        #endregion

        #region Quote
        public DataTableAdapter LgsQuote_P(DataTableRequest dr)
        {
            return _DbContext.LgsQuote_P(dr);
        }

        public LgsQuoteCE LgsQuote_S(DataTableRequest dr)
        {
            return _DbContext.LgsQuote_S(dr);



        }
        #endregion

        #region Supplier
        //SUNEXPERT
        public DataTableAdapter LgsSupplier_PG(DataTableRequest dr)
        {
            return _DbContext.LgsSupplier_PG(dr);
        }

        //SAP
        public DataTableAdapter LgsSupplier_P(DataTableRequest dr)
        {
            return _DbContext.LgsSupplier_P(dr);
        }
        public List<SupplierContactCE> LgsSupplierContact_L(string SupID)
        {
            return _DbContext.LgsSupplierContact_L(SupID);
        }
        public List<SupplierCE> LgsSupplier_search(String search)
        {
            return _DbContext.LgsSupplier_search(search);
        }
        public List<SupplierCE> LgsSupplier_ByRuc(LgsSupplierFilter flt)
        {
            return _DbContext.LgsSupplier_ByRuc(flt);
        }
        #endregion

        #region Purchase
        public LgsOrderPurchaseCE Lgs_OrderPurchase_ByID(LgsOrderPurchaseCE dr)
        {
            return _DbContext.Lgs_OrderPurchase_ByID(dr);
        }
        public DataTable LgsOrderPurchaseReport(LgsOrderPurchaseCE dr)
        {
            return _DbContext.LgsOrderPurchaseReport(dr);
        }
        public DataTable LgsOrderPurchasePDF(LgsOrderPurchaseCE dr)
        {
            return _DbContext.LgsOrderPurchasePDFF(dr);
        }
        public void Lgs_OrderPurchase_SetStatus(LgsOrderPurchaseCE dr)
        {
            _DbContext.Lgs_OrderPurchase_SetStatus(dr);
        }
        public List<PurchasingManagerCE> LgsPurchasingManager_L()
        {
            return _DbContext.LgsPurchasingManager_L();
        }
        public async Task<DataTableAdapter> LgsOrderPurchase_P(DataTableRequest rq)
        {
            return await _DbContext.LgsOrderPurchase_P(rq);
        }
        public DataTableAdapter LgsOrderPurchase_Pending_P(DataTableRequest rq)
        {
            return _DbContext.LgsOrderPurchase_Pending_P(rq);
        }

        public List<LgsOrderPurchase_LW> LgsOrderPurchase_LW(int UsrID, int requestID)
        {
            return _DbContext.LgsOrderPurchase_LW(UsrID, requestID);
        }

        public DataTableAdapter LgsOrderPurchase_ApprovalList(DataTableRequest rq)
        {
            return _DbContext.LgsOrderPurchase_ApprovalList(rq);
        }
        public List<TypePurchaseCE> LgsTypePurchase_L()
        {
            return _DbContext.LgsTypePurchase_L();
        }
        public List<OperationClassPurchaseCE> LgsOperationClassPurchase_L()
        {
            return _DbContext.LgsOperationClassPurchase_L();
        }


        #endregion

        #region acconuntConcept
        public List<ConceptServiceCE> LgsServiceConcept_L()
        {
            return _DbContext.LgsServiceConcept_L();
        }
        public List<ConceptServiceAccountCE> LgsAccountConcept_L(string ConName)
        {
            return _DbContext.LgsAccountConcept_L(ConName);
        }




        #endregion

        #region PaymentTerms
        public List<LgsPaymentTermsCE> LgsPaymentTerms_L(string search)
        {
            return _DbContext.LgsPaymentTerms_L(search);
        }
        #endregion

        #region Validar cuando el pedido que hace debe ser de la cantidad que ha solicitado
        public LgsRequirementDetailCE LgsRequirement_ValidateQuantityByPurchase(LgsRequirementCE obj)
        {
            return _DbContext.LgsRequirement_ValidateQuantityByPurchase(obj);
        }
        #endregion

        #region Traer todos los requerimiento que ya llegaron a almacen y que aún no han sido atendidos
        public List<LgsRequirementBlockCE> LgsRequirement_RequirementPurchaseByUser(LgsRequirementBlockCE obj)
        {
            return _DbContext.LgsRequirement_RequirementPurchaseByUser(obj);
        }
        #endregion

        #region Requirement FlowChart

        public DataTableAdapter LgsRequirement_FlowChart_P(DataTableRequest dr)
        {
            return _DbContext.LgsRequirement_FlowChart_P(dr);
        }
        public List<LgsOrderPurchaseCE> detailByOrder(LgsOrderPurchaseCE req)
        {
            return _DbContext.detailByOrder(req);
        }
        public List<LgsOrderOporCE> DetailOporByDoc(LgsOrderOporCE req)
        {
            return _DbContext.DetailOporByDoc(req);
        }
        public List<LgsOrderOporCE> DetailBillByDoc(LgsOrderOporCE req)
        {
            return _DbContext.DetailBillByDoc(req);
        }

        #endregion
        public LgsOrderPurchaseCE LgsOrderPurchase_ByOrdID(LgsOrderPurchase dr)
        {
            return _DbContext.LgsOrderPurchase_ByOrdID(dr);
        }

        public LgsRequirementDetail LgsRequirementDetail_GetById (int derID)
        {
            return _DbContext.LgsRequirementDetail_GetById(derID);
        }

        public void LgsOrderPurchase_UpdateDetailsAndMovements(int ordID, byte? typeOrder, int requestID)
        {
            _DbContext.LgsOrderPurchase_UpdateDetailsAndMovements(ordID, typeOrder, requestID);
        }
        public DataTableAdapter LgsExitSeals_P(DataTableRequest dtr)
        {
            return _DbContext.LgsExitSeals_P(dtr);
        }
        public DataTable LgsExitSeals_Excel(LgsExitSealsFilter obj)
        {
            return _DbContext.LgsExitSeals_Excel(obj);
        }
        public int Lgs_OrderPurchase_VerifyApproved(LgsOrderPurchase obj)
        {
            return _DbContext.Lgs_OrderPurchase_VerifyApproved(obj);
        }
        public List<LgsExitSealsCE> Lgs_Requirement_SealCodeByDerID(int? DerID)
        {
            return _DbContext.Lgs_Requirement_SealCodeByDerID(DerID);
        }

        public void LgsOrderPurchaseDetail_UpdateAccount (LgsOrderPurchaseDetailCE obj)
        {
            _DbContext.LgsOrderPurchaseDetail_UpdateAccount(obj);
        }
        public DataTableAdapter LgsQuotation_P(DataTableRequest dtr)
        {
            return _DbContext.LgsQuotation_P(dtr);
        }
        public LgsQuotationCE LgsQuotation_ByID(LgsQuotationCE dtr)
        {
            return _DbContext.LgsQuotation_ByID(dtr);
        }
        public string LgsQuotation_getEmailSupplier(string SupCode)
        {
            return _DbContext.LgsQuotation_getEmailSupplier(SupCode);
        }
        public LgsUserSupplierCE LgsQuotation_getUser(string ruc)
        {
            return _DbContext.LgsQuotation_getUser(ruc);
        }
        public LgsUserSupplierCE LgsQuotation_Invite(LgsUserSupplierCE usr)
        {
            return _DbContext.LgsQuotation_Invite(usr);
        }
    }
}
