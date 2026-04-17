using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzPackingResponsibleLinesDetailCE> FrzPackingResponsibleLines_L(FrzPackingResponsibleLinesDetailCE obj)
        {
            return _DbContext.FrzPackingResponsibleLines_L(obj);
        }

        public List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_L(FrzPackingResponsibleLinesCE obj)
        {
            return _DbContext.FrzPackingResponsibleLinesDetail_L(obj);
        }
        public FrzPackingResponsibleLinesCE FrzPackingResponsibleLinesDetail_I(FrzPackingResponsibleLinesCE obj)
        {
            return _DbContext.FrzPackingResponsibleLinesDetail_I(obj);
        }
        public List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_LR(FrzPackingResponsibleLinesCE obj)
        {
            return _DbContext.FrzPackingResponsibleLinesDetail_LR(obj);
        }
        public FrzPackingResponsibleLinesCE FrzPackingResponsibleLinesDetail_U(FrzPackingResponsibleLinesCE obj)
        {
            return _DbContext.FrzPackingResponsibleLinesDetail_U(obj);
        }



    }
}
