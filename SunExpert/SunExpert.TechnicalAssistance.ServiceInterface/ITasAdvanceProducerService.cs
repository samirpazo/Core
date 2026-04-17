using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region TasAdvanceProducer       
        DataTableAdapter TasAdvanceProducer_P(DataTableRequest dt);
        TasAdvanceProducerCE TasAdvanceProducer_ById(TasAdvanceProducerFilter flt);
        TasAdvanceProducer TasAdvanceProducer_Save(TasAdvanceProducer dt);
        List<SecUserCE> TasRequirementPermit_ListUser(TasRequirementPermitCE obj);
        List<SecApprovalCircuitCE> TasAdvanceProducer_GetCircuits(SecApprovalTransactionCE obj);
        List<TasAgriculturalFarmResponsibleCollectingCE> TasAdvanceProducerResponsibles_L(int FltID);
        Task<bool> TasAdvanceProducer_SyncSAP(int AdpID, SecUserSAPCE userSAP, int requestID);
        #endregion



        #region TasAdvanceProducerDetail_Save
        DataTableAdapter TasAdvanceProducerDetail_P(DataTableRequest dt, int AdpID);
        TasAdvanceProducerDetail TasAdvanceProducerDetail_Save(TasAdvanceProducerDetail obj);
        #endregion

        List<TasAdvanceProducerAttachment> TasAdvanceProducerAttachment_SaveList(List<TasAdvanceProducerAttachment> list);
        List<TasAdvanceProducerAttachmentCE> TasAdvanceProducerAttachment_P(int AdpID);
        DataTableAdapter TasAdvanceProducerFarmLot_P(DataTableRequest dt, int AdpID);
    }
}
