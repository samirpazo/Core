using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasCommitmentCarrierMaterial
        TasCommitmentCarrierMaterial TasCommitmentCarrierMaterial_Save(TasCommitmentCarrierMaterial obj);

        DataTableAdapter TasCommitmentCarrierMaterial_P(DataTableRequest dr);

        DataTable TasCommitmentLetterPDF(TasCommitmentCarrierMaterialCE obj);
        #endregion
    }
}
