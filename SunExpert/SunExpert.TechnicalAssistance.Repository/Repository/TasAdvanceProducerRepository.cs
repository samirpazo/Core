using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {

        public DataTableAdapter TasAdvanceProducer_P(DataTableRequest dt)
        {
            return _DbContext.TasAdvanceProducer_P(dt);
        }

        public DataTableAdapter TasAdvanceProducerDetail_P(DataTableRequest dt, int AdpID)
        {
            return _DbContext.TasAdvanceProducerDetail_P(dt, AdpID);
        }

        public TasAdvanceProducerCE TasAdvanceProducer_ById(TasAdvanceProducerFilter flt)
        {
            return _DbContext.TasAdvanceProducer_ById(flt);
        }

        public List<SecUserCE> TasRequirementPermit_ListUser(TasRequirementPermitCE obj)
        {
            return _DbContext.TasRequirementPermit_ListUser(obj);
        }

        public List<SecApprovalCircuitCE> TasAdvanceProducer_GetCircuits(SecApprovalTransactionCE obj)
        {
            return _DbContext.TasAdvanceProducer_GetCircuits(obj);
        }

        public SecAlertCE TasApprovalTransactionApproved(SecApprovalTransactionCE obj)
        {
            return _DbContext.TasApprovalTransactionApproved(obj);
        }

        public List<TasAgriculturalFarmResponsibleCollectingCE> TasAdvanceProducerResponsibles_L(int FltID)
        {
            return _DbContext.TasAdvanceProducerResponsibles_L(FltID);
        }

        public List<TasAdvanceProducerAttachmentCE> TasAdvanceProducerAttachment_P(int AdpID)
        {
            return _DbContext.TasAdvanceProducerAttachment_P(AdpID);
        }
        public DataTableAdapter TasAdvanceProducerFarmLot_P(DataTableRequest dt, int AdpID)
        {
            return _DbContext.TasAdvanceProducerFarmLot_P(dt, AdpID);
        }
        public TasProducerCE TasAdvanceProducer_ByProducer(string PrdCardCode)
        {
            return _DbContext.TasAdvanceProducer_ByProducer(PrdCardCode);
        }

    }
}
