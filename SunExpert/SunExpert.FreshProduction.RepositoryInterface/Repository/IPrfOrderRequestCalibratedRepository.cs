using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter PrfOrderRequestCalibrated_P(DataTableRequest dt);

        List<PrfOrderRequestCalibratedDetailCE> PrfOrderRequestCalibratedDetail_S(PrfOrderRequestCalibratedDetailCE obj);

        #region Obtener las ordenes activas
        List<PrfOrderRequestCalibratedCE> PrfOrderRequestCalibrated_InProcess();
        #endregion

        //PrfOrderRequestCalibrated PrfOrderRequestCalibrated_Save (PrfOrderRequestCalibrated dt);
    }
}
