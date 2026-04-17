using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        DataTableAdapter TasAdvanceProducer_P(DataTableRequest dt);

        DataTableAdapter TasAdvanceProducerDetail_P(DataTableRequest dt, int AdpID);
        TasAdvanceProducerCE TasAdvanceProducer_ById(TasAdvanceProducerFilter flt);

        List<SecUserCE> TasRequirementPermit_ListUser(TasRequirementPermitCE obj);
        List<SecApprovalCircuitCE> TasAdvanceProducer_GetCircuits(SecApprovalTransactionCE obj);
        SecAlertCE TasApprovalTransactionApproved(SecApprovalTransactionCE obj);

        List<TasAgriculturalFarmResponsibleCollectingCE> TasAdvanceProducerResponsibles_L(int FltID);
        List<TasAdvanceProducerAttachmentCE> TasAdvanceProducerAttachment_P(int AdpID);
        DataTableAdapter TasAdvanceProducerFarmLot_P(DataTableRequest dt, int AdpID);
        TasProducerCE TasAdvanceProducer_ByProducer(string PrdCardCode);

    }
}
