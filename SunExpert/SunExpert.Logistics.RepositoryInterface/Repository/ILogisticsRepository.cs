using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Security.Domain;

namespace SunExpert.Logistics.RepositoryInterface.Repository
{

    public partial interface ILogisticsRepository : IRepositoryDev
    {

        #region Obtener la lista de 
        int LgsOrderPurchase_VerifyUserLogistic(int UsrCreateID);
        #endregion


        #region Verificar si el requerimiento esta cargado en salida de mercancia
        int LgsRequirement_VerifyWareExit(LgsRequirementCE obj);
        #endregion


        #region Obtener los bienes y servicios
        List<LgsGoodServiceCE> LgsGoodService_List();
        #endregion

        #region  quote
        LgsQuoteCE LgsQuote_S(DataTableRequest dr);
        DataTableAdapter LgsQuote_P(DataTableRequest dr);
        #endregion

        #region actualizar dias desbloqueo
        int LgsArticleSap_UpdateDayUnlock(LgsArticleCE obj);
        #endregion

        #region listado de artículos SAP
        List<LgsArticleCE> LgsArticleSap_List(LgsArticleSapFilter fil);
        #endregion

        #region LgsArticle
        DataTableAdapter LgsArticles_P(DataTableRequest dr);
        DataTableAdapter LgsArticlesOutput_List(DataTableRequest dr);
        DataTableAdapter LgsArticlesInput_List(DataTableRequest dr);
        LgsArticleCE LgsArticleCE_Save(LgsArticleCE obj);
        List<LgsArticleCategoryCE> Lgs_article_category_search(LgsArticleCategoryCE obj);
        DataTable LgsArticleReport(DataTableRequest obj);

        #endregion

        #region LgsOrderTraceability
        List<LgsOrderTraceability> LgsOrderTraceability_List(string ArtCode);
        #endregion

        #region Supplier
        List<SupplierCE> LgsSupplier_search(string search);
        List<SupplierCE> LgsSupplier_ByRuc(LgsSupplierFilter flt);
        DataTableAdapter LgsSupplier_P(DataTableRequest dr);
        DataTableAdapter LgsSupplier_PG(DataTableRequest dr);

        List<SupplierContactCE> LgsSupplierContact_L(string supid);
        #endregion

        #region LgsRequirement
        LgsRequirementCE Lgs_Requirement_ByID(LgsRequirementCE dr);
        DataTableAdapter LgsRequirement_P(DataTableRequest dr);
        DataTableAdapter LgsRequirement_PH(DataTableRequest dr);
        DataTableAdapter LgsRequirement_Pending_P(DataTableRequest dr);
        DataTableAdapter LgsRequirementDetail_Authorize(DataTableRequest dr);
        DataTable LgsRequirementAuthorizeReport(LgsRequirementDetailCE obj);
        List<LgsRequirementDetailCE> LgsRequirementDetail_ByReq(LgsRequirementCE req);
        DataTableAdapter LgsRequirementDetail_Pagination(DataTableRequest dr);
        DataTable LgsRequirementCEReportReceive(LgsRequirementCE obj);
        DataTable LgsRequirementDetail_R(LgsRequirementCE obj);
        #endregion

        #region LgsItemsGroupArticle
        DataTableAdapter LgsItemsGroupArticle_P(DataTableRequest dr);

        #endregion


        #region LgsRequirementPermit
        DataTableAdapter LgsUser_P(DataTableRequest dr);
        List<LgsRequirementPermitCE> LgsRequirementPermit_ByUser(LgsRequirementPermitCE dr);
        List<SecUserCE> LgsRequirementPermit_ListUser(LgsRequirementPermitCE obj);
        DataTableAdapter LgsRequirementPermit_P(DataTableRequest dr);
        void CopyallPermit(int usrID, string usrs, int update);
        #endregion

        #region purschase
        DataTable LgsOrderPurchasePDF(LgsOrderPurchaseCE obj);
        DataTable LgsOrderPurchaseReport(LgsOrderPurchaseCE obj);
        List<PurchasingManagerCE> LgsPurchasingManager_L();
        List<TypePurchaseCE> LgsTypePurchase_L();
        List<OperationClassPurchaseCE> LgsOperationClassPurchase_L();
        Task<DataTableAdapter> LgsOrderPurchase_P(DataTableRequest dr);
        DataTableAdapter LgsOrderPurchase_Pending_P(DataTableRequest dr);
        List<LgsOrderPurchase_LW> LgsOrderPurchase_LW(int UsrID, int requestID);
        DataTableAdapter LgsOrderPurchase_ApprovalList(DataTableRequest dr);
        LgsOrderPurchaseCE Lgs_OrderPurchase_ByID(LgsOrderPurchaseCE dr);
        void Lgs_OrderPurchase_SetStatus(LgsOrderPurchaseCE ord);

        #endregion

        #region acconuntConcept
        List<ConceptServiceCE> LgsServiceConcept_L();
        List<ConceptServiceAccountCE> LgsAccountConcept_L(string ConName);

        #endregion

        #region paymentterms
        List<LgsPaymentTermsCE> LgsPaymentTerms_L(string search);
        #endregion

        #region Validar cuando el pedido que hace debe ser de la cantidad que ha solicitado
        LgsRequirementDetailCE LgsRequirement_ValidateQuantityByPurchase(LgsRequirementCE obj);
        #endregion

        #region Traer todos los requerimiento que ya llegaron a almacen y que aún no han sido atendidos
        List<LgsRequirementBlockCE> LgsRequirement_RequirementPurchaseByUser(LgsRequirementBlockCE obj);
        #endregion

        #region LgsRequirement FlowChart
        DataTableAdapter LgsRequirement_FlowChart_P(DataTableRequest dr);
        List<LgsOrderPurchaseCE> detailByOrder(LgsOrderPurchaseCE req);
        List<LgsOrderOporCE> DetailOporByDoc(LgsOrderOporCE req);
        List<LgsOrderOporCE> DetailBillByDoc(LgsOrderOporCE req);
        #endregion

        LgsOrderPurchaseCE LgsOrderPurchase_ByOrdID(LgsOrderPurchase dr);
        LgsRequirementDetail LgsRequirementDetail_GetById (int derID);
        void LgsOrderPurchase_UpdateDetailsAndMovements(int ordID, byte? typeOrder, int requestID);
        #region LgsExitSeals
        DataTableAdapter LgsExitSeals_P(DataTableRequest dtr);
        DataTable LgsExitSeals_Excel(LgsExitSealsFilter obj);
        #endregion
        int Lgs_OrderPurchase_VerifyApproved(LgsOrderPurchase obj);
        List<LgsExitSealsCE> Lgs_Requirement_SealCodeByDerID(int? DerID);
        void LgsOrderPurchaseDetail_UpdateAccount(LgsOrderPurchaseDetailCE obj);
        DataTableAdapter LgsQuotation_P(DataTableRequest dtr);
        LgsQuotationCE LgsQuotation_ByID(LgsQuotationCE dtr);
        string LgsQuotation_getEmailSupplier(string SupCode);
        LgsUserSupplierCE LgsQuotation_getUser(string ruc);
        LgsUserSupplierCE LgsQuotation_Invite(LgsUserSupplierCE usr);
    }
}
