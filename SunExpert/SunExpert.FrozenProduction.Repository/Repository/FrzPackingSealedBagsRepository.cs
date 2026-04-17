using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzPackingSealedBags_P(DataTableRequest dr)
        {
            return _DbContext.FrzPackingSealedBags_P(dr);
        }

        public List<FrzPackingSealedBagsCE> FrzPackingSealedBags_L(FrzPackingSealedBags obj)
        {
            return _DbContext.FrzPackingSealedBags_L(obj);
        }

        public List<FrzIncomePalletRepackingCE> FrzPackingSealedBags_L_Reempaque()
        {
            return _DbContext.FrzPackingSealedBags_L_Reempaque();
        }
        //public GenDefinitionDetailCE getTypePacking(GenDefinitionDetailCE obj)
        //{
        //    return _DbContext.getTypePacking(obj);
        //}
    }
}
