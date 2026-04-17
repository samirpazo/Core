using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrfOrderRequestCalibrated_P(DataTableRequest dt)
        {
            return _DbContext.PrfOrderRequestCalibrated_P(dt);
        }


        public List<PrfOrderRequestCalibratedDetailCE> PrfOrderRequestCalibratedDetail_S(PrfOrderRequestCalibratedDetailCE obj)
        {
            return _DbContext.PrfOrderRequestCalibratedDetail_S(obj);
        }


        #region Obtener las ordenes activas
        public List<PrfOrderRequestCalibratedCE> PrfOrderRequestCalibrated_InProcess()
        {
            return _DbContext.PrfOrderRequestCalibrated_InProcess();
        }
        #endregion


    }
}
