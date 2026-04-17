using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfOrderRequestCalibrated_P(DataTableRequest dt);
        PrfOrderRequestCalibrated PrfOrderRequestCalibrated_Save(PrfOrderRequestCalibrated obj);

        List<PrfOrderRequestCalibratedDetailCE> PrfOrderRequestCalibratedDetail_S(PrfOrderRequestCalibratedDetailCE obj);


        #region Obtener las ordenes activas
        List<PrfOrderRequestCalibratedCE> PrfOrderRequestCalibrated_InProcess();
        #endregion
    }
}
