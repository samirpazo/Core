using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        #region reporte de tratamiento de hidrotermino
        public List<PrfHydrothermalTreatmentReportCE> PrfHydrothermalTreatmentReport_R(PrfHydrothermalTreatmentReportFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfHydrothermalTreatmentReport_R(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region reporte de tratamiento hidrotermico
        public DataTable PrfHydrothermalTreatmentReportPdf_R(PrfHydrothermalTreatmentReportFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfHydrothermalTreatmentReportPdf_R(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

    }
}
