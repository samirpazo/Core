using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        void PrfCountingBoxesPresentation_S(PrfCountingBoxesPresentation obj);

        List<PrfCountingBoxesPresentationCE> PrfCountingBoxesPresentation_PackingBoxes(PrfCountingBoxesPresentationCE obj);

        #region Paginacion
        DataTableAdapter PrfCountingBoxesPresentation_P(DataTableRequest obj);
        DataTableAdapter PrfCountingBoxesConsolidated_P(DataTableRequest obj);
        #endregion

    }
}
