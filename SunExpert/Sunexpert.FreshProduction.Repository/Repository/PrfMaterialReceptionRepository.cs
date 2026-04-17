using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region pagination Material reception

        public DataTableAdapter TasMaterialReception_P(DataTableRequest dt)
        {
            return _DbContext.TasMaterialReception_p(dt);
        }

        #endregion

        public List<PrfMaterialReceptionCE> PrfMaterialReception_ListByCreateLotProduction(PrfMaterialReceptionCE obj)
        {
            return _DbContext.PrfMaterialReception_ListByCreateLotProduction(obj);
        }
    }
}
