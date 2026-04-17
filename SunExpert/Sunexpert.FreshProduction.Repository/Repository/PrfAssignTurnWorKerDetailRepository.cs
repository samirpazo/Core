using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;


namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrfTurnDetail_P(DataTableRequest obj)
        {
            return _DbContext.PrfTurnDetail_P(obj);
        }
        public DataTableAdapter PrfTurnDetail_P2(DataTableRequest obj)
        {
            return _DbContext.PrfTurnDetail_P2(obj);
        }
        public List<GenParameterQRCE> qr_List()
        {
            return _DbContext.qr_List();
        }

    }
}
