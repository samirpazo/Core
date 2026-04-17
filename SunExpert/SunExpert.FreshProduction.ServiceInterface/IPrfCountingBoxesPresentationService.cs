using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        void PrfCountingBoxesPresentation_S(PrfCountingBoxesPresentation CbpCode, int requestID);

        List<PrfCountingBoxesPresentationCE> PrfCountingBoxesPresentation_PackingBoxes(PrfCountingBoxesPresentationCE obj);

        #region Paginacion
        DataTableAdapter PrfCountingBoxesPresentation_P(DataTableRequest obj);

        DataTableAdapter PrfCountingBoxesConsolidated_P(DataTableRequest obj);
        #endregion

        #region Transferencia de Conteo de Etiquetas
        void PrfCountingBoxesPresentation_T(List<PrfCountingBoxesPresentation> obj);
        #endregion

    }
}
