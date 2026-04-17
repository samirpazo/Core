using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        #region Paginación
        public DataTableAdapter PrfChamberWarehouse_P(DataTableRequest dtr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfChamberWarehouse_P(dtr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return list;

        }
        #endregion

        public List<PrfChamberWarehouseCE> PrfChamberWarehouse_ByPltCorrelative(int PltCorrelative, int TypeDestiny)
        {
            List<PrfChamberWarehouseCE> list = new List<PrfChamberWarehouseCE>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    list = uow.FreshProductionRepository.PrfChamberWarehouse_ByPltCorrelative(PltCorrelative, TypeDestiny);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return list;
        }

        public PrfCoolingChamber PrfChamberWarehouse_S(PrfCoolingChamber obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CocID != 0 && obj.PltID != 0)
                    {
                        uow.FreshProductionRepository.PrfChamberWarehouse_S(obj);
                    }
                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
