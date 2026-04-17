using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {
        public DataTableAdapter FrzChamberCustomerBrand_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzChamberCustomerBrand_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public FrzChamberCustomerBrand FrzChamberCustomerBrand_Save(FrzChamberCustomerBrand obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CcbID != 0)
                    {

                        var list = obj.FrzChamberCustomerBrandDetail;

                        obj.FrzChamberCustomerBrandDetail = null;

                        uow.FrozenProductionRepository.Attach<FrzChamberCustomerBrand>(obj);

                        foreach (var item in list)
                        {
                            item.CcbID = obj.CcbID;
                            if (item.CbdID == 0)
                            {
                                uow.FrozenProductionRepository.Add(item);
                            }
                            else
                            {
                                uow.FrozenProductionRepository.Attach(item);

                            }

                        }


                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzChamberCustomerBrand>(obj);



                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }

        public List<FrzChamberCustomerBrandCE> FrzChamberCustomerBrand_L(FrzChamberCustomerBrandCE obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberCustomerBrand_L(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<FrzChamberCustomerBrandCE> ListClientBrans(int cumID, string Search)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.ListClientBrans(cumID, Search);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

    }
}
