using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region PrfCountingBoxesPresentation
        public void PrfCountingBoxesPresentation_S(PrfCountingBoxesPresentation obj)
        {
            _DbContext.PrfCountingBoxesPresentation_S(obj);
        }

        public List<PrfCountingBoxesPresentationCE> PrfCountingBoxesPresentation_PackingBoxes(PrfCountingBoxesPresentationCE obj)
        {
            return _DbContext.PrfCountingBoxesPresentation_PackingBoxes(obj);
        }
        #endregion

        #region Paginacion
        public DataTableAdapter PrfCountingBoxesPresentation_P(DataTableRequest obj)
        {
            return _DbContext.PrfCountingBoxesPresentation_P(obj);
        }
        public DataTableAdapter PrfCountingBoxesConsolidated_P(DataTableRequest obj)
        {
            return _DbContext.PrfCountingBoxesConsolidated_P(obj);
        }
        #endregion
    }
}
