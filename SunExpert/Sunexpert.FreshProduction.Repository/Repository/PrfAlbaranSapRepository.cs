using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrfAlbaranSap_P(DataTableRequest dt)
        {
            return _DbContext.PrfAlbaranSap_P(dt);
        }
        public PrfAlbaranSapCE PrfAlbaranSap_S(PrfAlbaranFilter obj)
        {
            return _DbContext.PrfAlbaranSap_S(obj);
        }
        public List<PrfAlbaranCardCode> PrfAlbaranExtracDataSap(PrfAlbaranSapLotCE obj)
        {
            return _DbContext.PrfAlbaranExtracDataSap(obj);
        }
        public List<PrfAlbaranCaliberSapCE> PrfAlbaranCaliberSap_S(PrfAlbaranFilter obj)
        {
            return _DbContext.PrfAlbaranCaliberSap_S(obj);
        }
        public PrfAlbaranSap PrfAlbaranSapAnulate_U(PrfAlbaranSap obj)
        {
            return _DbContext.PrfAlbaranSapAnulate_U(obj);
        }
        public DataTable PrfAlbaranSap_R(DataTableRequest dt)
        {
            return _DbContext.PrfAlbaranSap_R(dt);
        }
        public PrfAlbaranSapCE PrfAlbaranSap_verifSap(PrfAlbaranSap obj)
        {
            return _DbContext.PrfAlbaranSap_verifSap(obj);
        }
    }
}
