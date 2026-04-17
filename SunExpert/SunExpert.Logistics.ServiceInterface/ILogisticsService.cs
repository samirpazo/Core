using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Security.Domain;

namespace SunExpert.Logistics.ServiceInterface
{

    public partial interface ILogisticsService
    {

        #region Obtener la lista de 
        int LgsOrderPurchase_VerifyUserLogistic(int UsrCreateID);
        #endregion


        #region Obtener los bienes y servicios
        List<LgsGoodServiceCE> LgsGoodService_List();
        #endregion

        #region actualizar dias desbloqueo
        int LgsArticleSap_UpdateDayUnlock(LgsArticleCE obj);
        #endregion

        #region listado de artículos SAP
        List<LgsArticleCE> LgsArticleSap_List(LgsArticleSapFilter fil);
        #endregion

        #region LgsArticle
        List<LgsArticleCategoryCE> Lgs_article_category_search(LgsArticleCategoryCE obj);

        DataTableAdapter LgsArticles_P(DataTableRequest dr);
        DataTableAdapter LgsArticlesOutput_List(DataTableRequest dr);
        DataTableAdapter LgsArticlesInput_List(DataTableRequest dr);
        LgsArticleCE LgsArticle_Save(LgsArticleCE obj);
        DataTable LgsArticleReport(DataTableRequest obj);
        #endregion

        #region LgsOrderTraceability
        List<LgsOrderTraceability> LgsOrderTraceability_List(string ArtCode);
        #endregion

        #region quote
        DataTableAdapter LgsQuote_P(DataTableRequest dr);
        LgsQuoteCE LgsQuote_S(DataTableRequest dr);
        void LgsQuoteGroupSave(LgsQuoteGroup dr);
        void LgsQuoteSave(LgsQuote dr);
        #endregion

        #region Supplier        
        DataTableAdapter LgsSupplier_PG(DataTableRequest dr);
        void LgsSupplier_Save(LgsSupplier dr);
        List<SupplierCE> LgsSupplier_search(String search);
        List<SupplierCE> LgsSupplier_ByRuc(LgsSupplierFilter flt);
        DataTableAdapter LgsSupplier_P(DataTableRequest dr);
        List<SupplierContactCE> LgsSupplierContact_L(string supid);
        #endregion

        #region LgsRequirement
        LgsRequirementCE Lgs_Requirement_ByID(LgsRequirementCE dr);
        DataTableAdapter LgsRequirement_P(DataTableRequest dr);
        DataTableAdapter LgsRequirement_PH(DataTableRequest dr);
        DataTableAdapter LgsRequirement_Pending_P(DataTableRequest dr);
        DataTableAdapter LgsRequirementDetail_Authorize(DataTableRequest dr);
        DataTable LgsRequirementAuthorizeReport(LgsRequirementDetailCE obj);
        DataTableAdapter LgsRequirementDetail_Pagination(DataTableRequest dr);
        List<SecApprovalCircuitCE> LgsRequirement_Save(LgsRequirement obj, int AccID);
        List<LgsRequirementDetailCE> LgsRequirementDetail_ByReq(LgsRequirementCE req);
        DataTable LgsRequirementCEReportReceive(LgsRequirementCE obj);
        bool loadSAP(LgsRequirementCE obj, SecUserSAPCE userSAP);
        Task<bool> loadsapoutbound_api(LgsRequirementCE obj, SecUserSAPCE userSAP);
        DataTable LgsRequirementDetail_R(LgsRequirementCE obj);
        #endregion

        #region  LgsItemsGroupArticle
        DataTableAdapter LgsItemsGroupArticle_P(DataTableRequest dr);

        void LgsItemsGroupArticle_Save(LgsItemsGroupArticle dr);
        #endregion


        #region LgsRequirementPermit
        DataTableAdapter LgsUser_P(DataTableRequest dr);
        List<SecUserCE> LgsRequirementPermit_ListUser(LgsRequirementPermitCE obj);
        List<LgsRequirementPermitCE> LgsRequirementPermit_ByUser(LgsRequirementPermitCE dr);
        void LgsRequirementDetail_Save(List<LgsRequirementDetail> dr);
        DataTableAdapter LgsRequirementPermit_P(DataTableRequest dr);
        void LgsRequirementPermit_Save(LgsRequirementPermit dr);
        #endregion

        #region purschase
        DataTable LgsOrderPurchasePDF(LgsOrderPurchaseCE obj);
        LgsOrderPurchaseCE Lgs_OrderPurchase_ByID(LgsOrderPurchaseCE dr);
        List<PurchasingManagerCE> LgsPurchasingManager_L();
        List<TypePurchaseCE> LgsTypePurchase_L();
        List<OperationClassPurchaseCE> LgsOperationClassPurchase_L();
        void LgsOrderPurchase_SetStatus(LgsOrderPurchaseCE ord);
        #endregion

        #region acconuntConcept
        List<ConceptServiceCE> LgsServiceConcept_L();
        List<ConceptServiceAccountCE> LgsAccountConcept_L(string ConName);

        #endregion

        #region LgsOrder
        DataTable LgsOrderPurchaseReport(LgsOrderPurchaseCE obj);
        Task<DataTableAdapter> LgsOrderPurchase_P(DataTableRequest dr);
        DataTableAdapter LgsOrderPurchase_Pending_P(DataTableRequest dr);
        DataTableAdapter LgsOrderPurchase_ApprovalList(DataTableRequest dr);
        List<SecApprovalCircuitCE> LgsOrderPurcharse_Save(ref LgsOrderPurchase obj, int AccID, int requestID);
        bool LoadOrderPurcharseSAP(LgsOrderPurchaseCE obj, SecUserSAPCE userSAP, string urlAttach);
        Task<bool> LoadOrderPurcharseSAPDemo(LgsOrderPurchaseCE obj, SecUserSAPCE userSAP, string urlAttach);
        void LgsOrderPurchase_UpdateDetailsAndMovements(int ordID, byte? typeOrder, int requestID);
        List<LgsOrderPurchase_LW> LgsOrderPurchase_LW(int UsrID, int requestID);

        #endregion

        #region PaymentTerms
        List<LgsPaymentTermsCE> LgsPaymentTerms_L(string search);
        #endregion

        #region Validar cuando el pedido que hace debe ser de la cantidad que ha solicitado
        LgsRequirementDetailCE LgsRequirement_ValidateQuantityByPurchase(LgsRequirementCE obj);
        #endregion

        #region Traer todos los requerimiento que ya llegaron a almacen y que aún no han sido atendidos
        List<LgsRequirementBlockCE> LgsRequirement_RequirementPurchaseByUser(LgsRequirementBlockCE obj);
        #endregion

        #region guardar liberacion
        LgsRequirementDetailReleased LgsRequirementDetailReleased_Save(LgsRequirementDetailReleased obj);
        void CopyallPermit(int usrID, List<SecUserCE> usrs, int requestID);

        #endregion

        #region LgsRequirement FlowChart
        DataTableAdapter LgsRequirement_FlowChart_P(DataTableRequest dr);
        List<LgsOrderPurchaseCE> detailByOrder(LgsOrderPurchaseCE req);
        List<LgsOrderOporCE> DetailOporByDoc(LgsOrderOporCE req);
        List<LgsOrderOporCE> DetailBillByDoc(LgsOrderOporCE req);

        #endregion
        LgsOrderPurchaseCE LgsOrderPurchase_ByOrdID(LgsOrderPurchase obj);
        void LgsOrderPurchaseDetail_UpdateAccount(LgsOrderPurchaseDetailCE obj);

        #region LgsExitSeals
        DataTableAdapter LgsExitSeals_P(DataTableRequest dtr);
        LgsExitSeals LgsExitSeals_S(LgsExitSeals obj);
        DataTable LgsExitSeals_Excel(LgsExitSealsFilter obj);
        #endregion
        int Lgs_OrderPurchase_VerifyApproved(LgsOrderPurchase obj);
        List<LgsExitSealsCE> Lgs_Requirement_SealCodeByDerID(int? DerID);
        LgsQuotation LgsQuotation_S(LgsQuotation obj);
        DataTableAdapter LgsQuotation_P(DataTableRequest dtr);
        LgsQuotationCE LgsQuotation_ByID(LgsQuotationCE dtr);
        string LgsQuotation_getEmailSupplier(string SupCode);
        LgsUserSupplierCE LgsQuotation_getUser(string ruc);
        LgsUserSupplierCE LgsQuotation_Invite(LgsUserSupplierCE usr);
    }
}